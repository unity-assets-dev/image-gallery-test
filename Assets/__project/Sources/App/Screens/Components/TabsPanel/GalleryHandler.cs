using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public interface IPreloadTarget {
    void Wait();
    
    void SetImage(Texture2D texture);
    void ImageNotFound();
}

public interface IRemoteCommands {
    void Get(string id, IPreloadTarget target);
}

[CreateAssetMenu(menuName = "Create GalleryHolder", fileName = "GalleryHolder", order = 0)]
public class GalleryHandler: ScriptableObject, IRemoteCommands {
    
    [SerializeField] private string _endPoint = "http://data.ikppbb.com/test-task-unity-data/pics/";
    [SerializeField] private int _theadsCount = 4;
    
    private readonly Dictionary<string, Texture2D> _gallery = new ();
    private readonly Queue<RemotePreloadCommand> _commands = new ();
    private readonly List<RemotePreloadCommand> _executed = new();
    
    private RemotePreloadCommand _command;
    

    public void Get(string id, IPreloadTarget target) {
        if (_gallery.TryGetValue(id, out var texture)) {
            target.SetImage(texture);
            return;
        }
        
        AddCommand(id, target);
    }
    
    private void AddCommand(string id, IPreloadTarget target) {
        _commands.Enqueue(new RemotePreloadCommand(id, _endPoint, target));
        NextCommand();
    }

    private void OnCommandCompleted(RemotePreloadCommand command, UnityWebRequest.Result result) {
        if (result == UnityWebRequest.Result.Success) {
            _gallery[command.Id] = command.Content;
            command.OnComplete -= OnCommandCompleted;
        }
        
        _executed.Remove(command);

        NextCommand();
    }

    private void NextCommand() {
        if (_executed.Count >= _theadsCount) return;
        
        var command = _commands.Dequeue();
        command.OnComplete += OnCommandCompleted;
        command.Execute();
        
        _executed.Add(command);
    }
}

public class RemotePreloadCommand {
    
    private readonly string _path;
    private readonly IPreloadTarget _target;

    public string Id { get; }
    public Texture2D Content;

    public event Action<RemotePreloadCommand, UnityWebRequest.Result> OnComplete;
    
    public RemotePreloadCommand(string path, string endPoint, IPreloadTarget target) {
        _path = Path.Combine(endPoint, path + ".jpg");
        Id = path;
        _target = target;
        _target.Wait();
    }

    public void Execute() {
        var remote =  UnityWebRequestTexture.GetTexture(_path);
        var operation = remote.SendWebRequest();

        operation.completed += OnDownloadOperationCompleted;

        void OnDownloadOperationCompleted(AsyncOperation _) {
            operation.completed -= OnDownloadOperationCompleted;
            try {
                Content = DownloadHandlerTexture.GetContent(remote);
            
                if (operation.webRequest.result == UnityWebRequest.Result.Success) {
                    _target.SetImage(Content);
                }
                else {
                    _target.ImageNotFound();
                }
                
                OnComplete?.Invoke(this, operation.webRequest.result);
            }
            catch {
                OnComplete?.Invoke(this, UnityWebRequest.Result.DataProcessingError);
            }
            
        }
    }
    
}
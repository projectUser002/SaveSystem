using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {

        Container.Bind<ISaver>().To<JSONSaver>().AsSingle();

        ISaver saver = Container.Resolve<ISaver>();
        SavePointsData initialData = saver.Load();

        ScoreManager scoreManager = new ScoreManager(initialData);
        Container.Bind<ScoreManager>().FromInstance(scoreManager).AsSingle();

        Container.Bind<UIManager>().FromComponentInHierarchy().AsSingle();
        Container.Bind<InputHandler>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameController>().FromComponentInHierarchy().AsSingle();
    }
}
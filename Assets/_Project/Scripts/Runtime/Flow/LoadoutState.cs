using MautKaKuva.Data;
using UnityEngine;

namespace MautKaKuva.Flow
{
    public sealed class LoadoutState : IGameState
    {
        private readonly GameSession session;
        private readonly GameStateMachine machine;
        private readonly GameStates states;

        public LoadoutState(GameSession session, GameStateMachine machine, GameStates states)
        {
            this.session = session;
            this.machine = machine;
            this.states = states;
        }

        public void Enter()
        {
            session.HudStatic.SetVisible(false);
            session.Hud.SetVisible(false);
            session.ResultPanel.Hide();
            session.LoadoutPanel.SetVisible(true);
            session.Loadout.Clear();
            ShowWeapons();
            ShowLevel();
            Subscribe();
        }

        public void Exit()
        {
            Unsubscribe();
            session.LoadoutPanel.SetVisible(false);
        }

        public void Tick()
        {
        }

        public void FixedTick()
        {
        }

        private void Subscribe()
        {
            session.LoadoutPanel.WeaponClicked += OnWeaponClicked;
            session.LoadoutPanel.PreviousClicked += OnPrevious;
            session.LoadoutPanel.NextClicked += OnNext;
            session.LoadoutPanel.StartClicked += OnStart;
        }

        private void Unsubscribe()
        {
            session.LoadoutPanel.WeaponClicked -= OnWeaponClicked;
            session.LoadoutPanel.PreviousClicked -= OnPrevious;
            session.LoadoutPanel.NextClicked -= OnNext;
            session.LoadoutPanel.StartClicked -= OnStart;
        }

        private void ShowWeapons()
        {
            GameConfig config = session.Database.Config;
            int highest = session.Progress.HighestUnlockedLevel;
            session.LoadoutPanel.SetWeapons(WeaponUnlocks.GetUnlocked(session.Database.Weapons, highest, config.UnlockEverything));
            session.LoadoutPanel.Refresh(session.Loadout, config.PlayerMaxHealth);
        }

        private void ShowLevel()
        {
            session.SelectedLevel = Mathf.Clamp(session.SelectedLevel, 1, session.MaxSelectableLevel());
            session.LoadoutPanel.SetLevel(session.Database.Levels.GetLevel(session.SelectedLevel));
        }

        private void OnWeaponClicked(WeaponData weapon)
        {
            float maxHealth = session.Database.Config.PlayerMaxHealth;
            session.Loadout.Toggle(weapon, maxHealth);
            session.LoadoutPanel.Refresh(session.Loadout, maxHealth);
        }

        private void OnPrevious()
        {
            session.SelectedLevel--;
            ShowLevel();
        }

        private void OnNext()
        {
            session.SelectedLevel++;
            ShowLevel();
        }

        private void OnStart()
        {
            machine.Change(states.Playing);
        }
    }
}

using GTA;
using GTA.Native;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BreatheFireMod
{
    /// <summary>
    /// Breathe Fire Mod - позволяет стрелять огнём из персонажа при зажатии клавиши J
    /// </summary>
    public class BreatheFireScript : Script
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private int _fxHandle = 0;
        private readonly string FxAsset = "core";
        private readonly string FxName = "ent_sht_flame";
        private readonly float FxScale = 2.0f;

        public BreatheFireScript()
        {
            Tick += OnTick;
        }

        private void OnTick(object sender, EventArgs e)
        {
            Ped playerPed = Game.Player.Character;
            if (playerPed == null || !playerPed.Exists()) return;

            // Проверяем удержание клавиши J
            bool isHoldingJ = (GetAsyncKeyState((int)Keys.J) & 0x8000) != 0;

            if (!isHoldingJ)
            {
                // Удаляем эффект, если J не зажата
                if (_fxHandle != 0)
                {
                    Function.Call(Hash.REMOVE_PARTICLE_FX, _fxHandle, false);
                    _fxHandle = 0;
                }
                return;
            }

            // Загружаем ассет частиц
            if (!Function.Call<bool>(Hash.HAS_NAMED_PTFX_ASSET_LOADED, FxAsset))
            {
                Function.Call(Hash.REQUEST_NAMED_PTFX_ASSET, FxAsset);
                return;
            }

            // Создаём эффект огня изо рта
            if (_fxHandle == 0)
            {
                int headBone = Function.Call<int>(Hash.GET_PED_BONE_INDEX, playerPed.Handle, 0x796E); // SKEL_Head

                Function.Call(Hash.USE_PARTICLE_FX_ASSET, FxAsset);
                _fxHandle = Function.Call<int>(
                    Hash.START_PARTICLE_FX_LOOPED_ON_ENTITY_BONE,
                    FxName,
                    playerPed.Handle,
                    0.0f, 0.25f, 0.0f,   // смещение (вперёд ко рту)
                    -90.0f, 0.0f, 0.0f,  // поворот (огонь вперёд)
                    headBone,
                    FxScale,
                    0, 0, 0
                );

                // Настраиваем параметры эффекта
                if (_fxHandle != 0)
                {
                    Function.Call(Hash.SET_PARTICLE_FX_LOOPED_EVOLUTION, _fxHandle, "flow", 1.0f, 0);
                    Function.Call(Hash.SET_PARTICLE_FX_LOOPED_EVOLUTION, _fxHandle, "damage", 1.0f, 0);
                }
            }
        }
    }
}

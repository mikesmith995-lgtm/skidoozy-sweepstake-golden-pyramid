using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mkey;

/*
    27.08.2020 - first
 */
namespace Mkey
{
    public class PrefabInstantiator : MonoBehaviour
    {
        [SerializeField]
        private GameObject prefab;
        [SerializeField]
        private AudioClip fireupSound;

        private GameObject fireObject;

        private SoundMaster MSound { get { return SoundMaster.Instance; } }

        public void InstantiatePrefab()
        {
            if (prefab)
            {
                fireObject = Instantiate(prefab, transform);

                MSound.PlayClip(0, fireupSound);

                DestryInTime();
            }
        }

        public void DestryInTime() {

            StartCoroutine(DestroyInTimeCoroutine(5));
        }

        private IEnumerator DestroyInTimeCoroutine(float duration) {

            yield return new WaitForSeconds(duration);

            Destroy(fireObject);
        }
    }
}

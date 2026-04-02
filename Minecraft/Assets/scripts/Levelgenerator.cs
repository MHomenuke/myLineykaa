using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Levelgenerator : MonoBehaviour
{
    private const int P_count = 5;
    private const int P_height = 6;
    private const int P_base = P_height*2-1;
    int x=0, y=0, z=0;
    [SerializeField] GameObject cube;
     void CreatePyramid(Vector3 pos){
        int offsetX =  0,offsetZ = 0;
        for(int y = 0;  y<P_height; y++){
            for(int x = (int)pos.x+offsetX; x<pos.x+P_base-offsetX; x++){
                for(int z = (int)pos.z+offsetZ; z<pos.z+P_base-offsetZ; z++){

                GameObject tempObj = Instantiate(cube, new Vector3(x + 0.5f, y + 0.5f, z + 0.5f), Quaternion.identity);
                /*if(y%2==0){
                tempObj.GetComponent<MeshRenderer>().material.color = new color(0f,0f,0.5f);
                }
                else{
                 tempObj.GetComponent<MeshRenderer>().material.color = new color(0f,0.5f,0f);
                }
                */
                }
            }
            offsetX++;
            offsetZ++;
        }
        }
            void Start(){
                for (int x = 0;x<P_count;x++){
                    for (int z = 0;z<P_count;z++){
                           CreatePyramid( new Vector3 (x*P_base,0,z*P_base));
                    }
                }

    }

     }



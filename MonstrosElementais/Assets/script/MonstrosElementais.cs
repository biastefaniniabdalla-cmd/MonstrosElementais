using UnityEngine;

public class MonstrosElementais : MonoBehaviour
{
    [SerializeField] private int escolhaJogador;
    int CPUescolha;
    int pontosJogador;
    int pontosCPU;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(" jogador, escolha um monstro. 1-fogo. 2-água. 3-pedra");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)

        {
            CPUescolha = Random.Range(1, 4);

            if (escolhaJogador == 1)
            { 
                if(CPUescolha == 1)
                {
                    print("empate, jogador escolheu fogo e cpu fogo");
                }
                if (CPUescolha == 2)
                {
                    print(" a CPU venceu, jogador escolheu fogo e cpu água");
                    pontosCPU++;
                }
                if (CPUescolha == 3)
                {
                    print("o jogador venceu , jogador escolheu fogo e cpu pedra");
                    pontosJogador++;
                }
            }


            if (escolhaJogador == 2)
            {
                if (CPUescolha == 1)
                {
                    print("o jogador venceu, jogador escolheu água e cpu fogo");
                    pontosJogador++;
                }
                if (CPUescolha == 2)
                {
                    print(" empate, jogador escolheu água e cpu água");
                }
                if (CPUescolha == 3)
                {
                    print("a CPU venceu, jogador escolheu água e cpu pedra");
                    pontosCPU++;
                }
            }

            if (escolhaJogador == 3)
            {
                if (CPUescolha == 1)
                {
                    print("a CPU venceu, jogador escolheu pedra e cpu fogo");
                    pontosCPU++;
                }
                if (CPUescolha == 2)
                {
                    print(" o jogador venceu, jogador escolheu pedra e cpu água");
                    pontosJogador++;
                }
                if (CPUescolha == 3)
                {

                    print("empate, jogador escolheu pedra e cpu pedra");
                }
             
            }
            print("-------------------------------------------------------------------------");
            print("pontuação da CPU:  " + pontosCPU + " pontuação do jogador: " + pontosJogador);
            print("-------------------------------------------------------------------------");

        }

        if (pontosJogador == 3)
        {
            print ("parabens jogador você venceu!!!!!");
            print("-------------------------------------------------------------------------");
            print("pontuação da CPU:  " + pontosCPU + " pontuação do jogador: " + pontosJogador);
        }
        if (pontosCPU == 3)
        {
            print ("Poxa que pena, a CPU venceu :(");
            print("-------------------------------------------------------------------------");
            print("pontuação da CPU:  " + pontosCPU + " pontuação do jogador: " + pontosJogador);
        }

      
    }

}

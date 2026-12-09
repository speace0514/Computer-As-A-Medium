using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using System;

public class PlayerController : MonoBehaviour
{

    public int lives;
    private float speed;
    public bool invincible = false;
    private bool hasShield = false;
    private bool isSprinting = false;
    private bool isStaminaRegen = false;
    public bool canMove = true;

    private GameManager gameManager;

    private float horizontalInput;
    private float verticalInput;
    private float staminaDrain = 35f;
    private float staminaRegen = 20f;
    private float staminaRegenTimer;
    private float stamina = 100f;
    private float displayedStamina;
    public Image staminaFill;

    public GameObject bulletPrefab;
    public GameObject explosionPrefab;
    public GameObject shieldPrefab;
    public GameObject dashPrefab;
    private int whichPowerup = 4;
    [SerializeField] private float verticalScreenLimitUp;
    [SerializeField] private float verticalScreenLimitDown;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        lives = 3;
        speed = 5.0f;
        displayedStamina = stamina;
        gameManager.ChangeLivesText(lives);
        shieldPrefab.SetActive(false);
        dashPrefab.SetActive(false);
        staminaFill = GameObject.Find("StaminaFill").GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Shooting();
        StaminaDisplay();
    }

    public void LoseALife()
    {
        if (hasShield)
        {
            hasShield = false;
            shieldPrefab.SetActive(false);
            gameManager.PlaySound(1);
            return;

        }
        lives--;
        gameManager.ChangeLivesText(lives);
        invincible = true;
        StartCoroutine(InvincibleOff());
        if (lives == 0)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.StartLoseSequence();
        }
    }
    IEnumerator InvincibleOff()
    {
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.4f);
        yield return new WaitForSeconds(2f);
        GetComponent<SpriteRenderer>().color = Color.white;
        invincible = false;
    }
    void StaminaRecharge()
    {  
        if (isSprinting)
        {
            isStaminaRegen = false;
            return;
        }
        if (isStaminaRegen == false)
        {
            staminaRegenTimer = 100f;
            isStaminaRegen = true;
        }
        if (staminaRegenTimer > 0)
        {
            staminaRegenTimer -= Time.deltaTime * 60f;

        }
        else if (staminaRegenTimer <= 0 && stamina < 100)
        {
            stamina += staminaRegen * Time.deltaTime;
        }

    }
    void Shooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            gameManager.PlaySound(4);
            Instantiate(bulletPrefab, transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);
        }
    }

    void Movement()
    {
        float horizontalScreenSize = gameManager.horizontalScreenSize;
        float verticalScreenSize = gameManager.verticalScreenSize;
        //checks if shift is being held and there is enough stamina to sprint and makes you sprint
        if (!canMove)
            return;
        if (stamina > 0 && Input.GetKey(KeyCode.LeftShift) == true)
        {
            isSprinting = true;
            stamina -= staminaDrain * Time.deltaTime;
            dashPrefab.SetActive(true);
        }
        else
        {
            isSprinting = false;
            dashPrefab.SetActive(false);
        }
        //If you lift shift, it starts a coroutine
        if (Input.GetKeyUp(KeyCode.LeftShift) || isStaminaRegen)
        {
            StaminaRecharge();
        }
        horizontalInput = Input.GetAxis("Horizontal") * 1.25f;
        verticalInput = Input.GetAxis("Vertical") * .75f;

        //Move the player
        if (transform.position.y <= verticalScreenLimitUp && transform.position.y >= -verticalScreenLimitDown)
        {
            transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * Time.deltaTime * speed * (isSprinting ? 1.8f : 1f));
        }
        //If the player runs against a vertical boundary, they move 0 past the boundary and move regular speed back towards the play area
        else if (transform.position.y > verticalScreenLimitUp)
        {
            transform.Translate(new Vector3(horizontalInput, verticalInput * .5f - Math.Abs(verticalInput) * .5f, 0) * Time.deltaTime * speed * (isSprinting ? 1.8f : 1f));
        }
        else if (transform.position.y < -verticalScreenLimitDown)
        {
            transform.Translate(new Vector3(horizontalInput, verticalInput * .5f + Math.Abs(verticalInput) * .5f, 0) * Time.deltaTime * speed * (isSprinting ? 1.8f : 1f));
        }
        //Player leaves the screen horizontally
        if (Math.Abs(transform.position.x) >= horizontalScreenSize + 1)
        {
            transform.Translate(new Vector3(transform.position.x * -2, 0, 0));
        }
    }

    void StaminaDisplay()
    {
        displayedStamina = Mathf.Lerp(
        displayedStamina,
        stamina,
        5f * Time.deltaTime
        );

        staminaFill.fillAmount = displayedStamina / 100;
    }
    public void PowerUp()
    {
     
        switch (whichPowerup)
        {
            case 1:
            case 2:
            case 3:
            case 4:
                if (hasShield == false)
                {
                    hasShield = true;
                    shieldPrefab.SetActive(true);
                    gameManager.PlaySound(0);
                }
                break;
        }
        
    }
}

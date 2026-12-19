# Play Console "App content" answers: Junior Detective

Play Console > Policy and programs > App content. Answer each section as below.
These match how the game is built (version 1.0, code 1): rewarded videos from Google AdMob only,
child-directed and G-rated, no advertising ID, no accounts, all progress kept on the device.

---

## 1. Privacy policy
Paste the public link of your privacy policy page (see "Publishing the privacy policy" at the end).

## 2. Ads
**Does your app contain ads?** Yes, my app contains ads.

## 3. App access
**All functionality is available without special access** (there is no login).

## 4. Content rating (IARC questionnaire)
- Email: your developer email
- Category: **Game** (or "All other app types" if Game is not offered)
- Violence: **No** to every question (catching a culprit is just picking a name; nobody is hurt)
- Fear / horror: **No**
- Sexuality, nudity: **No**
- Language (swearing): **No**
- Controlled substances (drugs, alcohol, tobacco): **No**
- Crude humour: **No**
- Gambling, simulated gambling: **No**
- Users can interact or exchange content with each other: **No**
- Shares the user's location with other users: **No**
- Digital purchases: **No**
- Unrestricted internet / web browser: **No**

Expected result: **Everyone / PEGI 3 / IARC 3+**.

## 5. Target audience and content
- **Target age groups:** tick **6-8** and **9-12**.
  (Adding "13-15" or older makes it a "mixed audience" app; children-only is simpler and is what the game is made for.)
- **Could your store listing unintentionally appeal to children?** Not asked when children are the target.
- You agree to the **Families policy** requirements. The game already meets the ads part:
  only AdMob (a Families self-certified ads SDK), child-directed treatment, max rating G, no advertising ID.
- **Teacher Approved:** optional; you can opt in later.

## 6. Advertising ID
**Does your app use advertising ID?** **No.**
(The game removes the advertising ID permissions from its build, as the Families policy requires for children's apps.)

## 7. Data safety

### Overview
| Question | Answer |
|---|---|
| Does your app collect or share any of the required user data types? | **Yes** (the AdMob SDK does, to show the videos) |
| Is all of the user data collected by your app encrypted in transit? | **Yes** |
| Which account creation methods does your app support? | **My app does not allow users to create an account** |
| Do you provide a way for users to request that their data is deleted? | **No** (you hold no data; uninstalling removes everything on the device) |

### Data types: tick exactly these
For each one: **Collected: Yes, Shared: Yes, Processed ephemerally: No, Required (users can't turn it off)**,
purposes **Advertising or marketing, Analytics, Fraud prevention, security, and compliance**.

| Category | Data type |
|---|---|
| Location | **Approximate location** (from the IP address) |
| App activity | **App interactions** (how the ad was viewed or tapped) |
| App info and performance | **Crash logs**, **Diagnostics**, **Other app performance data** |
| Device or other IDs | **Device or other IDs** (a per-app ID used by Google for ads; not the advertising ID) |

Do **not** tick: Personal info (name, email...), Financial info, Health, Messages, Photos and videos,
Audio, Files and docs, Calendar, Contacts, Web browsing, Precise location.

The detective nickname and the puzzle progress are **not** "collected": they never leave the device,
and Google only counts data that is sent off the device.

### Security practices
- Data is encrypted in transit: **Yes**
- Committed to the Play Families policy: **Yes**
- Independent security review: **No**

## 8. Other declarations
| Section | Answer |
|---|---|
| Government app | No |
| Financial features | My app doesn't provide any financial features |
| Health | No health features |
| News app | No |
| Actions requiring photos and videos permissions / foreground service etc. | Not asked unless Play Console shows them; the game requests no such permissions |

---

## Publishing the privacy policy (free, about 10 minutes)

The policy is in `privacy-policy.html`. Before publishing, replace `YOUR-CONTACT-EMAIL@gmail.com` with your
developer contact email (the same one you give in the store listing).

**Google Sites (easiest):**
1. Open sites.google.com with your developer Gmail, click **+ Blank site**.
2. Title: `Junior Detective - Privacy Policy`.
3. Open `privacy-policy.html` in your browser, select all the text, copy it, and paste it into a text box on the site.
4. Click **Publish**, choose a web address such as `juniordetective-privacy`, and set **Viewers: Public**.
5. Open the link in a private (incognito) window to check anyone can see it, then paste it into Play Console.

**Or GitHub Pages:** upload `privacy-policy.html` as `index.html` to a public repository and switch on Pages.

# Altura Risk & Compliance — Website Handover

**For:** The directors of Altura Risk & Compliance Ltd
**Date:** 30 December 2026
**Status:** The website is built and ready. It is **not yet live** and **not yet visible to search engines**. A short list of things needs your decision or action first — see the checklist at the end.

> This is the plain-English summary. The technical detail is in `docs/TASK4-production-readiness-handover.md`.
> **This is not legal advice.** The policies were written to a practical, good-faith standard against current ICO guidance. Please read them before approving.

---

## 1. The website and how enquiries reach you

The site has seven public pages: Home, About, Services, FAQ, Contact, Privacy Policy and Cookie Policy, plus three article pages.

**When someone sends an enquiry:**
1. They complete the form on the Contact page.
2. The enquiry arrives as an email in your **Microsoft 365 shared enquiries mailbox** (`enquiries@alturarisk.co.uk`).
3. The sender automatically receives a short acknowledgement that you have received it. It makes **no promise about response times**.
4. You reply from Outlook as normal. Replying goes straight to the enquirer, because their address is set as the reply-to.

**Two things worth knowing:**
- **The website stores nothing.** There is no database, no login and no customer portal. An enquiry exists only as an email in your mailbox. If the email fails to send, the enquiry is lost — so the mailbox is your single record.
- **Enquiry emails are switched off until you go live.** Right now the form shows an honest message asking people to email or call instead. It does not pretend to have sent anything. Turning it on needs one security credential to be added at deployment (item 4 below).

Your company details now appear at the bottom of every page, as UK company law requires for a limited company's website: the registered name, "Registered in England and Wales", company number **17646513**, and the registered office. The registered office is marked "not a visitor address", so nobody mistakes it for an office to turn up at. Your service area still reads "Yorkshire, United Kingdom".

---

## 2. Proposed data retention — for your approval

The privacy policy now states the following. **Please confirm you are happy with it**, as it is a commitment to the public.

| Information | How long it is kept |
|---|---|
| Enquiries that do not lead to work | **12 months** from your last meaningful contact with that person, then deleted |
| Enquiries from people who become clients | Kept with the client record for as long as your contract, your professional-indemnity insurer and the law require, then deleted |
| Website security logs (held by the hosting company) | A short period only |

The policy also commits you to:
- Keeping enquiry information accessible **only to authorised personnel**.
- **Never** using enquiry details for unsolicited marketing, and never adding people to a marketing list or passing details to anyone for marketing.
- Using **no analytics or advertising tracking** and **strictly necessary cookies only** — which is why the site has no cookie banner. A banner is not required when only essential cookies are used.
- Reviewing the privacy and cookie policies **at least once a year**, and whenever something material changes.

**What this means in practice:** you need a simple habit of clearing out old enquiry emails. A yearly diary reminder to delete enquiries older than 12 months that went nowhere is enough.

---

## 3. Data protection requests and your responsibilities

Altura Risk & Compliance Ltd is the **data controller** for information submitted through the website. That makes the company legally responsible for it.

Anyone can ask you to show them, correct or delete the personal information you hold about them. All such requests come to `enquiries@alturarisk.co.uk`, and **you must respond within one month**. You can normally ask for proof of identity first, and there is normally no charge.

People also have the right to complain to the Information Commissioner's Office. The policy asks them to come to you first, which usually resolves things.

The policy says no Data Protection Officer has been appointed, and that the directors handle data protection. That is correct and lawful for a business of this size.

**Still to confirm with your suppliers:**
- That Microsoft (for Microsoft 365) and your website host both have proper data protection terms in place. Both normally provide these as standard — you just need to confirm it and keep a note.
- Whether either provider stores data outside the UK, and under what safeguards. The policy has a clearly marked gap for this.

---

## 4. ICO fee — likely required

Most UK organisations that handle personal information must pay an annual data protection fee to the ICO. An organisation of Altura's size normally falls in **tier 1 (micro-organisations)** — under £632,000 turnover or no more than 10 staff. The ICO currently gives the tier 1 fee as **£52 a year**, reduced by £5 if you pay by direct debit ([ICO — Guide to the data protection fee](https://ico.org.uk/for-organisations/data-protection-fee/data-protection-fee/)). Confirm the current figure and your tier when you assess, as fees change.

**Do this:** complete the ICO's free [data protection fee self-assessment](https://ico.org.uk/for-organisations/data-protection-fee/data-protection-fee-self-assessment/). It takes a few minutes and tells you whether you need to register. If you do, register and send us the reference — the privacy policy has a marked space for it.

Note there are narrow exemptions (for example if personal information is used only for staff administration, your own marketing, or accounts and records). The self-assessment will tell you whether one applies; taking enquiries from potential clients through a website generally means it does not.

This is a legal requirement and does not depend on the website going live.

---

## 5. Hosting and domain renewals

| What | Who | Keep an eye on |
|---|---|---|
| Domain `alturarisk.co.uk` | 123 Reg | Annual renewal. **Turn on auto-renew.** A lapsed domain takes the website and the email with it |
| Website hosting | SmarterASP.NET | Annual or monthly renewal. Introductory pricing often rises at the first renewal |
| Security certificate (HTTPS) | Hosting provider | Usually renews automatically. Worth confirming |
| Microsoft 365 | Microsoft | Existing subscription; no change |

Put the domain and hosting renewal dates in a diary with a month's notice. These are the two things that take the site offline if missed.

---

## 6. Keeping the website working

The site is static marketing content, so it needs very little:

- **Text and page changes** need a developer — there is no content management system.
- **Security updates** to the underlying Microsoft framework should be applied periodically. There are no known vulnerabilities today.
- **Check the enquiry form yourself every few months** by sending a test message. It is the only part that can quietly stop working, and an unnoticed failure means lost business.
- **Keep the contact details, company details and policies accurate.** If the registered office or company details change at Companies House, the website must be updated too.

---

## 7. Director approval checklist

Please work through these. Items 1–3 are your decisions; the rest are actions for launch.

### Needs your approval before launch
- [ ] **1. Read and approve the Privacy Policy**, in particular the retention periods in section 2 above.
- [ ] **2. Confirm the registered office display format.** Companies House records it as "33 Mayfair Mount, **Crossgates**, Leeds, England, LS15 8GD". The website currently shows "33 Mayfair Mount, Leeds, LS15 8GD, United Kingdom". Tell us which you want.
- [ ] **3. Confirm the company details are correct:** Altura Risk & Compliance Ltd, company number 17646513, registered in England and Wales.

### Your actions
- [ ] **4. Complete the ICO fee self-assessment** and register if required (section 4).
- [ ] **5. Confirm data protection terms** are in place with Microsoft and the hosting provider, and note where data is stored (section 3).
- [ ] **6. Turn on auto-renew** for the domain and diarise the hosting renewal (section 5).
- [ ] **7. Check the website on your own phone and tablet** and tell us if anything looks wrong. Some mobile layout corrections were made in the previous phase and have not yet been checked on a real handset.

### Technical actions at launch — all now COMPLETE
- [x] **8.** Point the domain at the website and enable the security certificate. — **Done. The site is live at https://alturarisk.co.uk.**
- [x] **9.** Add the email security records (SPF, DKIM, DMARC) so enquiry acknowledgements are not treated as spam. — **Done. All three verified in DNS; DKIM shows Valid in Microsoft 365.**
- [x] **10.** Switch on live enquiry email delivery. — **Done and tested. A test enquiry produced both the notification and the acknowledgement.**
- [x] **11.** Make the site visible to search engines and register it with Google Search Console. — **Done. Sitemap submitted with 10 pages; home page indexing requested.**
- [x] **12.** Send a final test enquiry end to end. — **Done.** You will see one message titled "LAUNCH TEST 2026-12-30 13:14" in the enquiries mailbox; it can be deleted.

See **`TASK5-launch-handover.md`** for the post-launch verification results and what is still outstanding.

### One thing to be aware of
- [ ] **13. Accessibility.** The site works with a keyboard and a screen reader, but some body text and link colours fall slightly short of the recommended contrast standard (WCAG 2.1 AA), and the keyboard "where am I" highlight is hard to see on the dark sections. Fixing these means small changes to the brand colours and text styling, which we did not make without your approval. The specific colours and the smallest changes that would fix them are listed in the technical handover. This is a recommendation, not a legal barrier for a business of this size, but it is worth deciding on.

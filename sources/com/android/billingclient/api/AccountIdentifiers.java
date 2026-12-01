package com.android.billingclient.api;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AccountIdentifiers {
    public final String a;
    public final String b;

    public AccountIdentifiers(String str, String str2) {
        this.a = str;
        this.b = str2;
    }

    public String getObfuscatedAccountId() {
        return this.a;
    }

    public String getObfuscatedProfileId() {
        return this.b;
    }
}

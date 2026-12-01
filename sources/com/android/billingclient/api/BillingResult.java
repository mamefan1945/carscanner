package com.android.billingclient.api;

import defpackage.n03;
import defpackage.pr2;
import defpackage.rz2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class BillingResult {
    public int a;
    public int b;
    public String c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public int a;
        public int b = 0;
        public String c = "";

        private Builder() {
        }

        public BillingResult build() {
            BillingResult billingResult = new BillingResult();
            billingResult.a = this.a;
            billingResult.b = this.b;
            billingResult.c = this.c;
            return billingResult;
        }

        public Builder setDebugMessage(String str) {
            this.c = str;
            return this;
        }

        public Builder setOnPurchasesUpdatedSubResponseCode(int i) {
            this.b = i;
            return this;
        }

        public Builder setResponseCode(int i) {
            this.a = i;
            return this;
        }
    }

    public static Builder newBuilder() {
        Builder builder = new Builder();
        builder.b = 0;
        builder.c = "";
        return builder;
    }

    public String getDebugMessage() {
        return this.c;
    }

    public int getOnPurchasesUpdatedSubResponseCode() {
        return this.b;
    }

    public int getResponseCode() {
        return this.a;
    }

    public final String toString() {
        int i = this.a;
        int i2 = rz2.zza;
        n03 n03Var = pr2.b;
        Integer numValueOf = Integer.valueOf(i);
        return "Response Code: " + (!n03Var.containsKey(numValueOf) ? pr2.RESPONSE_CODE_UNSPECIFIED : (pr2) n03Var.get(numValueOf)).toString() + ", Debug Message: " + this.c;
    }
}

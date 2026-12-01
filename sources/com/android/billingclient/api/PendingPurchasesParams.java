package com.android.billingclient.api;

import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PendingPurchasesParams {
    public final boolean a;

    public PendingPurchasesParams(boolean z) {
        this.a = z;
    }

    public static Builder newBuilder() {
        return new Builder(0);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public boolean a;
        public boolean b;

        private Builder() {
        }

        public PendingPurchasesParams build() {
            if (this.a) {
                return new PendingPurchasesParams(this.b);
            }
            jj1.h("Pending purchases for one-time products must be supported.");
            return null;
        }

        public Builder enableOneTimeProducts() {
            this.a = true;
            return this;
        }

        public Builder enablePrepaidPlans() {
            this.b = true;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}

package com.android.billingclient.api;

import defpackage.gm2;
import defpackage.k23;
import defpackage.u13;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d extends gm2 {
    public final BillingConfigResponseListener b;
    public final u13 c;
    public final int d;

    public d(BillingConfigResponseListener billingConfigResponseListener, k23 k23Var, int i) {
        super("com.android.vending.billing.IInAppBillingGetBillingConfigCallback", (byte) 1);
        this.b = billingConfigResponseListener;
        this.c = k23Var;
        this.d = i;
    }
}

package com.google.android.datatransport;

import defpackage.sd;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ProductData {
    public static ProductData withProductId(Integer num) {
        return new sd(num);
    }

    public abstract Integer getProductId();
}

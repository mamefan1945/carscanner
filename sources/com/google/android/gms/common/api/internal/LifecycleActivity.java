package com.google.android.gms.common.api.internal;

import android.app.Activity;
import android.content.ContextWrapper;
import defpackage.e03;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LifecycleActivity {
    public final Activity a;

    public LifecycleActivity(Activity activity) {
        e03.h(activity, "Activity must not be null");
        this.a = activity;
    }

    @Deprecated
    public LifecycleActivity(ContextWrapper contextWrapper) {
        throw new UnsupportedOperationException();
    }
}

package com.google.android.gms.common.api.internal;

import android.os.Looper;
import android.text.TextUtils;
import defpackage.e03;
import defpackage.jj1;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class a {
    public static ListenerHolder a(Looper looper, Object obj, String str) {
        e03.h(obj, "Listener must not be null");
        e03.h(looper, "Looper must not be null");
        e03.h(str, "Listener type must not be null");
        return new ListenerHolder(looper, obj, str);
    }

    public static ListenerHolder b(Object obj, String str, Executor executor) {
        e03.h(obj, "Listener must not be null");
        e03.h(executor, "Executor must not be null");
        return new ListenerHolder(obj, str, executor);
    }

    public static ListenerHolder.ListenerKey c(Object obj, String str) {
        e03.h(obj, "Listener must not be null");
        if (!TextUtils.isEmpty(str)) {
            return new ListenerHolder.ListenerKey(obj, str);
        }
        jj1.h("Listener type must not be empty");
        return null;
    }
}

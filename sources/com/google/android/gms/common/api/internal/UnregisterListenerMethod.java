package com.google.android.gms.common.api.internal;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.Api.AnyClient;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class UnregisterListenerMethod<A extends Api.AnyClient, L> {
    public final ListenerHolder.ListenerKey a;

    public UnregisterListenerMethod(ListenerHolder.ListenerKey<L> listenerKey) {
        this.a = listenerKey;
    }

    public ListenerHolder.ListenerKey<L> getListenerKey() {
        return this.a;
    }

    public abstract void unregisterListener(A a, TaskCompletionSource<Boolean> taskCompletionSource);
}

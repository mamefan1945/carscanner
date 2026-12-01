package com.google.android.gms.common.api.internal;

import com.google.android.gms.common.Feature;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.Api.AnyClient;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.d40;
import defpackage.e03;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class RegistrationMethods<A extends Api.AnyClient, L> {
    public final RegisterListenerMethod<A, L> register;
    public final UnregisterListenerMethod zaa;
    public final Runnable zab;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder<A extends Api.AnyClient, L> {
        public RemoteCall a;
        public RemoteCall b;
        public ListenerHolder d;
        public Feature[] e;
        public int g;
        public Runnable c = d40.c;
        public boolean f = true;

        private Builder() {
        }

        public RegistrationMethods<A, L> build() {
            e03.b(this.a != null, "Must set register function");
            e03.b(this.b != null, "Must set unregister function");
            e03.b(this.d != null, "Must set holder");
            ListenerHolder.ListenerKey<L> listenerKey = this.d.getListenerKey();
            e03.h(listenerKey, "Key must not be null");
            return new RegistrationMethods<>(new c(this, this.d, this.e, this.f, this.g), new d(this, listenerKey), this.c);
        }

        public Builder<A, L> onConnectionSuspended(Runnable runnable) {
            this.c = runnable;
            return this;
        }

        public Builder<A, L> register(RemoteCall<A, TaskCompletionSource<Void>> remoteCall) {
            this.a = remoteCall;
            return this;
        }

        public Builder<A, L> setAutoResolveMissingFeatures(boolean z) {
            this.f = z;
            return this;
        }

        public Builder<A, L> setFeatures(Feature... featureArr) {
            this.e = featureArr;
            return this;
        }

        public Builder<A, L> setMethodKey(int i) {
            this.g = i;
            return this;
        }

        public Builder<A, L> unregister(RemoteCall<A, TaskCompletionSource<Boolean>> remoteCall) {
            this.b = remoteCall;
            return this;
        }

        public Builder<A, L> withHolder(ListenerHolder<L> listenerHolder) {
            this.d = listenerHolder;
            return this;
        }
    }

    public /* synthetic */ RegistrationMethods(c cVar, d dVar, Runnable runnable) {
        this.register = cVar;
        this.zaa = dVar;
        this.zab = runnable;
    }

    public static <A extends Api.AnyClient, L> Builder<A, L> builder() {
        Builder<A, L> builder = new Builder<>();
        builder.c = d40.c;
        builder.f = true;
        return builder;
    }
}

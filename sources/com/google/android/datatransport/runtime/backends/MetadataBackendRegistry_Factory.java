package com.google.android.datatransport.runtime.backends;

import android.content.Context;
import com.google.android.datatransport.runtime.dagger.internal.Factory;
import defpackage.k01;
import defpackage.wt;
import javax.inject.Provider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MetadataBackendRegistry_Factory implements Factory<k01> {
    public final Provider a;
    public final Provider b;

    public MetadataBackendRegistry_Factory(Provider<Context> provider, Provider<wt> provider2) {
        this.a = provider;
        this.b = provider2;
    }

    public static MetadataBackendRegistry_Factory create(Provider<Context> provider, Provider<wt> provider2) {
        return new MetadataBackendRegistry_Factory(provider, provider2);
    }

    public static k01 newInstance(Context context, Object obj) {
        return new k01(context, (wt) obj);
    }

    @Override // javax.inject.Provider
    public k01 get() {
        return newInstance((Context) this.a.get(), this.b.get());
    }
}

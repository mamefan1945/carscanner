package com.google.android.datatransport.runtime.backends;

import android.content.Context;
import com.google.android.datatransport.runtime.dagger.internal.Factory;
import com.google.android.datatransport.runtime.time.Clock;
import defpackage.wt;
import javax.inject.Provider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CreationContextFactory_Factory implements Factory<wt> {
    public final Provider a;
    public final Provider b;
    public final Provider c;

    public CreationContextFactory_Factory(Provider<Context> provider, Provider<Clock> provider2, Provider<Clock> provider3) {
        this.a = provider;
        this.b = provider2;
        this.c = provider3;
    }

    public static CreationContextFactory_Factory create(Provider<Context> provider, Provider<Clock> provider2, Provider<Clock> provider3) {
        return new CreationContextFactory_Factory(provider, provider2, provider3);
    }

    public static wt newInstance(Context context, Clock clock, Clock clock2) {
        return new wt(context, clock, clock2);
    }

    @Override // javax.inject.Provider
    public wt get() {
        return newInstance((Context) this.a.get(), (Clock) this.b.get(), (Clock) this.c.get());
    }
}

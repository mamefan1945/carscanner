package com.google.android.datatransport.runtime.scheduling.persistence;

import android.content.Context;
import com.google.android.datatransport.runtime.dagger.internal.Factory;
import defpackage.dr1;
import javax.inject.Provider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SchemaManager_Factory implements Factory<dr1> {
    public final Provider a;
    public final Provider b;
    public final Provider c;

    public SchemaManager_Factory(Provider<Context> provider, Provider<String> provider2, Provider<Integer> provider3) {
        this.a = provider;
        this.b = provider2;
        this.c = provider3;
    }

    public static SchemaManager_Factory create(Provider<Context> provider, Provider<String> provider2, Provider<Integer> provider3) {
        return new SchemaManager_Factory(provider, provider2, provider3);
    }

    public static dr1 newInstance(Context context, String str, int i) {
        return new dr1(context, str, i);
    }

    @Override // javax.inject.Provider
    public dr1 get() {
        return newInstance((Context) this.a.get(), (String) this.b.get(), ((Integer) this.c.get()).intValue());
    }
}

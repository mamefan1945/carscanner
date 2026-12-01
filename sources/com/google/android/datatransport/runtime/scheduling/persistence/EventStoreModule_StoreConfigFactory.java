package com.google.android.datatransport.runtime.scheduling.persistence;

import com.google.android.datatransport.runtime.dagger.internal.Factory;
import com.google.android.datatransport.runtime.dagger.internal.Preconditions;
import defpackage.s60;
import defpackage.v60;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EventStoreModule_StoreConfigFactory implements Factory<s60> {
    public static EventStoreModule_StoreConfigFactory create() {
        return v60.a;
    }

    public static s60 storeConfig() {
        return (s60) Preconditions.checkNotNullFromProvides(s60.a);
    }

    @Override // javax.inject.Provider
    public s60 get() {
        return storeConfig();
    }
}

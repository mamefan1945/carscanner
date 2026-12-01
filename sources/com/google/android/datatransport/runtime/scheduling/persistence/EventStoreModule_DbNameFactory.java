package com.google.android.datatransport.runtime.scheduling.persistence;

import com.google.android.datatransport.runtime.dagger.internal.Factory;
import com.google.android.datatransport.runtime.dagger.internal.Preconditions;
import defpackage.t60;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EventStoreModule_DbNameFactory implements Factory<String> {
    public static EventStoreModule_DbNameFactory create() {
        return t60.a;
    }

    public static String dbName() {
        return (String) Preconditions.checkNotNullFromProvides("com.google.android.datatransport.events");
    }

    @Override // javax.inject.Provider
    public String get() {
        return dbName();
    }
}

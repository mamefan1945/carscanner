package com.google.android.datatransport.runtime;

import com.google.android.datatransport.runtime.dagger.internal.Factory;
import com.google.android.datatransport.runtime.dagger.internal.Preconditions;
import defpackage.c70;
import defpackage.oh0;
import java.util.concurrent.Executor;
import java.util.concurrent.Executors;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ExecutionModule_ExecutorFactory implements Factory<Executor> {
    public static ExecutionModule_ExecutorFactory create() {
        return c70.a;
    }

    public static Executor executor() {
        return (Executor) Preconditions.checkNotNullFromProvides(new oh0(Executors.newSingleThreadExecutor(), (byte) 1));
    }

    @Override // javax.inject.Provider
    public Executor get() {
        return executor();
    }
}

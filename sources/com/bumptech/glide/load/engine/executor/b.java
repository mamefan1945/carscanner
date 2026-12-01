package com.bumptech.glide.load.engine.executor;

import java.util.concurrent.ThreadFactory;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements ThreadFactory {
    public final ThreadFactory a;
    public final String b;
    public final GlideExecutor.UncaughtThrowableStrategy c;
    public final boolean d;
    public final AtomicInteger e = new AtomicInteger();

    public b(ThreadFactory threadFactory, String str, GlideExecutor.UncaughtThrowableStrategy uncaughtThrowableStrategy, boolean z) {
        this.a = threadFactory;
        this.b = str;
        this.c = uncaughtThrowableStrategy;
        this.d = z;
    }

    @Override // java.util.concurrent.ThreadFactory
    public final Thread newThread(Runnable runnable) {
        Thread threadNewThread = this.a.newThread(new a(this, runnable));
        threadNewThread.setName("glide-" + this.b + "-thread-" + this.e.getAndIncrement());
        return threadNewThread;
    }
}

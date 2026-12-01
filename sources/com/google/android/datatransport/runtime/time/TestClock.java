package com.google.android.datatransport.runtime.time;

import defpackage.jj1;
import java.util.concurrent.atomic.AtomicLong;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class TestClock implements Clock {
    public final AtomicLong a;

    public TestClock(long j) {
        this.a = new AtomicLong(j);
    }

    public void advance(long j) {
        if (j >= 0) {
            this.a.addAndGet(j);
        } else {
            jj1.h("cannot advance time backwards.");
        }
    }

    @Override // com.google.android.datatransport.runtime.time.Clock
    public long getTime() {
        return this.a.get();
    }

    public void tick() {
        advance(1L);
    }
}

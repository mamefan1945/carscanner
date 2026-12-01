package com.google.android.datatransport.runtime.time;

import com.google.android.datatransport.runtime.dagger.internal.Factory;
import com.google.android.datatransport.runtime.dagger.internal.Preconditions;
import defpackage.k22;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TimeModule_EventClockFactory implements Factory<Clock> {
    public static TimeModule_EventClockFactory create() {
        return k22.a;
    }

    public static Clock eventClock() {
        return (Clock) Preconditions.checkNotNullFromProvides(new WallTimeClock());
    }

    @Override // javax.inject.Provider
    public Clock get() {
        return eventClock();
    }
}

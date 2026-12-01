package com.bumptech.glide.util;

import android.os.SystemClock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LogTime {
    public static final double a = 1.0d / Math.pow(10.0d, 6.0d);

    private LogTime() {
    }

    public static double getElapsedMillis(long j) {
        return (getLogTime() - j) * a;
    }

    public static long getLogTime() {
        return SystemClock.elapsedRealtimeNanos();
    }
}

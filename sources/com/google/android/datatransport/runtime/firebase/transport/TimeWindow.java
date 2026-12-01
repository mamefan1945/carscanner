package com.google.android.datatransport.runtime.firebase.transport;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TimeWindow {
    public static final TimeWindow c = new Builder().build();
    public final long a;
    public final long b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public long a = 0;
        public long b = 0;

        public TimeWindow build() {
            return new TimeWindow(this.a, this.b);
        }

        public Builder setEndMs(long j) {
            this.b = j;
            return this;
        }

        public Builder setStartMs(long j) {
            this.a = j;
            return this;
        }
    }

    public TimeWindow(long j, long j2) {
        this.a = j;
        this.b = j2;
    }

    public static TimeWindow getDefaultInstance() {
        return c;
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    public long getEndMs() {
        return this.b;
    }

    public long getStartMs() {
        return this.a;
    }
}

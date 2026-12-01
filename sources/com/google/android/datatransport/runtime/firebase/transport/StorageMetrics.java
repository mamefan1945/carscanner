package com.google.android.datatransport.runtime.firebase.transport;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class StorageMetrics {
    public static final StorageMetrics c = new Builder().build();
    public final long a;
    public final long b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public long a = 0;
        public long b = 0;

        public StorageMetrics build() {
            return new StorageMetrics(this.a, this.b);
        }

        public Builder setCurrentCacheSizeBytes(long j) {
            this.a = j;
            return this;
        }

        public Builder setMaxCacheSizeBytes(long j) {
            this.b = j;
            return this;
        }
    }

    public StorageMetrics(long j, long j2) {
        this.a = j;
        this.b = j2;
    }

    public static StorageMetrics getDefaultInstance() {
        return c;
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    public long getCurrentCacheSizeBytes() {
        return this.a;
    }

    public long getMaxCacheSizeBytes() {
        return this.b;
    }
}

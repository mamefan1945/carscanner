package com.google.android.datatransport.runtime.firebase.transport;

import com.google.firebase.encoders.annotations.Encodable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class GlobalMetrics {
    public static final GlobalMetrics b = new Builder().build();
    public final StorageMetrics a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public StorageMetrics a = null;

        public GlobalMetrics build() {
            return new GlobalMetrics(this.a);
        }

        public Builder setStorageMetrics(StorageMetrics storageMetrics) {
            this.a = storageMetrics;
            return this;
        }
    }

    public GlobalMetrics(StorageMetrics storageMetrics) {
        this.a = storageMetrics;
    }

    public static GlobalMetrics getDefaultInstance() {
        return b;
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    @Encodable.Ignore
    public StorageMetrics getStorageMetrics() {
        StorageMetrics storageMetrics = this.a;
        return storageMetrics == null ? StorageMetrics.getDefaultInstance() : storageMetrics;
    }

    @Encodable.Field
    public StorageMetrics getStorageMetricsInternal() {
        return this.a;
    }
}

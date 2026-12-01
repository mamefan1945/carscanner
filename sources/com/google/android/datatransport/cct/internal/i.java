package com.google.android.datatransport.cct.internal;

import defpackage.ld;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends ExperimentIds.Builder {
    public byte[] a;
    public byte[] b;

    @Override // com.google.android.datatransport.cct.internal.ExperimentIds.Builder
    public final ExperimentIds build() {
        return new ld(this.a, this.b);
    }

    @Override // com.google.android.datatransport.cct.internal.ExperimentIds.Builder
    public final ExperimentIds.Builder setClearBlob(byte[] bArr) {
        this.a = bArr;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.ExperimentIds.Builder
    public final ExperimentIds.Builder setEncryptedBlob(byte[] bArr) {
        this.b = bArr;
        return this;
    }
}

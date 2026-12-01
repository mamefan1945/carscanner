package com.google.android.datatransport.cct.internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n extends NetworkConnectionInfo.Builder {
    public NetworkConnectionInfo.NetworkType a;
    public NetworkConnectionInfo.MobileSubtype b;

    @Override // com.google.android.datatransport.cct.internal.NetworkConnectionInfo.Builder
    public final NetworkConnectionInfo build() {
        return new o(this.a, this.b);
    }

    @Override // com.google.android.datatransport.cct.internal.NetworkConnectionInfo.Builder
    public final NetworkConnectionInfo.Builder setMobileSubtype(NetworkConnectionInfo.MobileSubtype mobileSubtype) {
        this.b = mobileSubtype;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.NetworkConnectionInfo.Builder
    public final NetworkConnectionInfo.Builder setNetworkType(NetworkConnectionInfo.NetworkType networkType) {
        this.a = networkType;
        return this;
    }
}

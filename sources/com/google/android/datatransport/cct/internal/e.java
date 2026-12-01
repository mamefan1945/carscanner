package com.google.android.datatransport.cct.internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends ClientInfo.Builder {
    public ClientInfo.ClientType a;
    public AndroidClientInfo b;

    @Override // com.google.android.datatransport.cct.internal.ClientInfo.Builder
    public final ClientInfo build() {
        return new f(this.a, this.b);
    }

    @Override // com.google.android.datatransport.cct.internal.ClientInfo.Builder
    public final ClientInfo.Builder setAndroidClientInfo(AndroidClientInfo androidClientInfo) {
        this.b = androidClientInfo;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.ClientInfo.Builder
    public final ClientInfo.Builder setClientType(ClientInfo.ClientType clientType) {
        this.a = clientType;
        return this;
    }
}

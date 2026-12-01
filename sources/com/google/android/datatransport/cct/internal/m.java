package com.google.android.datatransport.cct.internal;

import defpackage.my1;
import defpackage.pd;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m extends LogRequest.Builder {
    public Long a;
    public Long b;
    public ClientInfo c;
    public Integer d;
    public String e;
    public List f;
    public QosTier g;

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final m a(Integer num) {
        this.d = num;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final m b(String str) {
        this.e = str;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final LogRequest build() {
        String strConcat = this.a == null ? " requestTimeMs" : "";
        if (this.b == null) {
            strConcat = strConcat.concat(" requestUptimeMs");
        }
        if (strConcat.isEmpty()) {
            return new pd(this.a.longValue(), this.b.longValue(), this.c, this.d, this.e, this.f, this.g);
        }
        my1.k("Missing required properties:".concat(strConcat));
        return null;
    }

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final LogRequest.Builder setClientInfo(ClientInfo clientInfo) {
        this.c = clientInfo;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final LogRequest.Builder setLogEvents(List list) {
        this.f = list;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final LogRequest.Builder setQosTier(QosTier qosTier) {
        this.g = qosTier;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final LogRequest.Builder setRequestTimeMs(long j) {
        this.a = Long.valueOf(j);
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.LogRequest.Builder
    public final LogRequest.Builder setRequestUptimeMs(long j) {
        this.b = Long.valueOf(j);
        return this;
    }
}

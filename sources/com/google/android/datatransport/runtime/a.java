package com.google.android.datatransport.runtime;

import defpackage.cs;
import defpackage.jd;
import defpackage.my1;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends EventInternal.Builder {
    public String a;
    public Integer b;
    public EncodedPayload c;
    public Long d;
    public Long e;
    public Map f;
    public Integer g;
    public String h;
    public byte[] i;
    public byte[] j;

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal build() {
        String strConcat = this.a == null ? " transportName" : "";
        if (this.c == null) {
            strConcat = strConcat.concat(" encodedPayload");
        }
        if (this.d == null) {
            strConcat = strConcat.concat(" eventMillis");
        }
        if (this.e == null) {
            strConcat = strConcat.concat(" uptimeMillis");
        }
        if (this.f == null) {
            strConcat = strConcat.concat(" autoMetadata");
        }
        if (strConcat.isEmpty()) {
            return new jd(this.a, this.b, this.c, this.d.longValue(), this.e.longValue(), this.f, this.g, this.h, this.i, this.j);
        }
        my1.k("Missing required properties:".concat(strConcat));
        return null;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final Map getAutoMetadata() {
        Map map = this.f;
        if (map != null) {
            return map;
        }
        my1.k("Property \"autoMetadata\" has not been set");
        return null;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setAutoMetadata(Map map) {
        if (map != null) {
            this.f = map;
            return this;
        }
        cs.h("Null autoMetadata");
        return null;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setCode(Integer num) {
        this.b = num;
        return this;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setEncodedPayload(EncodedPayload encodedPayload) {
        if (encodedPayload != null) {
            this.c = encodedPayload;
            return this;
        }
        cs.h("Null encodedPayload");
        return null;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setEventMillis(long j) {
        this.d = Long.valueOf(j);
        return this;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setExperimentIdsClear(byte[] bArr) {
        this.i = bArr;
        return this;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setExperimentIdsEncrypted(byte[] bArr) {
        this.j = bArr;
        return this;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setProductId(Integer num) {
        this.g = num;
        return this;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setPseudonymousId(String str) {
        this.h = str;
        return this;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setTransportName(String str) {
        if (str != null) {
            this.a = str;
            return this;
        }
        cs.h("Null transportName");
        return null;
    }

    @Override // com.google.android.datatransport.runtime.EventInternal.Builder
    public final EventInternal.Builder setUptimeMillis(long j) {
        this.e = Long.valueOf(j);
        return this;
    }
}

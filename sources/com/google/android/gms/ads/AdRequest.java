package com.google.android.gms.ads;

import android.content.Context;
import android.os.Bundle;
import defpackage.fu;
import defpackage.j83;
import java.util.ArrayList;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AdRequest {
    public static final String DEVICE_ID_EMULATOR = "B3EEABB8EE11C2BE770B684D95219ECB";
    public static final int ERROR_CODE_APP_ID_MISSING = 8;
    public static final int ERROR_CODE_INTERNAL_ERROR = 0;
    public static final int ERROR_CODE_INVALID_AD_STRING = 11;
    public static final int ERROR_CODE_INVALID_REQUEST = 1;
    public static final int ERROR_CODE_MEDIATION_NO_FILL = 9;
    public static final int ERROR_CODE_NETWORK_ERROR = 2;
    public static final int ERROR_CODE_NO_FILL = 3;
    public static final int ERROR_CODE_REQUEST_ID_MISMATCH = 10;
    public static final int MAX_CONTENT_URL_LENGTH = 512;
    protected final j83 zza;

    public AdRequest(AbstractAdRequestBuilder abstractAdRequestBuilder) {
        this.zza = new j83(abstractAdRequestBuilder.zza);
    }

    public final j83 a() {
        return this.zza;
    }

    public String getAdString() {
        return this.zza.k;
    }

    public String getContentUrl() {
        return this.zza.a;
    }

    @Deprecated
    public <T extends fu> Bundle getCustomEventExtrasBundle(Class<T> cls) {
        Bundle bundle = this.zza.d.getBundle("com.google.android.gms.ads.mediation.customevent.CustomEventAdapter");
        if (bundle != null) {
            return bundle.getBundle(cls.getName());
        }
        return null;
    }

    public Bundle getCustomTargeting() {
        return this.zza.h;
    }

    public Set<String> getKeywords() {
        return this.zza.c;
    }

    public List<String> getNeighboringContentUrls() {
        j83 j83Var = this.zza;
        j83Var.getClass();
        return new ArrayList(j83Var.b);
    }

    public <T> Bundle getNetworkExtrasBundle(Class<T> cls) {
        return this.zza.d.getBundle(cls.getName());
    }

    public String getRequestAgent() {
        return this.zza.e;
    }

    public boolean isTestDevice(Context context) {
        return this.zza.a(context);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder extends AbstractAdRequestBuilder<Builder> {
        public AdRequest build() {
            return new AdRequest(this);
        }

        @Override // com.google.android.gms.ads.AbstractAdRequestBuilder
        public Builder self() {
            return this;
        }
    }
}

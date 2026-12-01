package com.google.android.gms.common.api.internal;

import com.google.android.gms.common.api.Api;
import defpackage.d72;
import defpackage.o7;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ApiKey<O extends o7> {
    public final int a;
    public final Api b;
    public final o7 c;
    public final String d;

    public ApiKey(Api api, o7 o7Var, String str) {
        this.b = api;
        this.c = o7Var;
        this.d = str;
        this.a = Arrays.hashCode(new Object[]{api, o7Var, str});
    }

    public static <O extends o7> ApiKey<O> getSharedApiKey(Api<O> api, O o, String str) {
        return new ApiKey<>(api, o, str);
    }

    public final boolean equals(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof ApiKey)) {
            return false;
        }
        ApiKey apiKey = (ApiKey) obj;
        return d72.i(this.b, apiKey.b) && d72.i(this.c, apiKey.c) && d72.i(this.d, apiKey.d);
    }

    public final int hashCode() {
        return this.a;
    }

    public final String zaa() {
        return this.b.zad();
    }
}

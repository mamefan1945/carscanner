package com.google.android.gms.ads;

import android.os.Bundle;
import android.text.TextUtils;
import com.google.ads.mediation.admob.AdMobAdapter;
import com.google.android.gms.ads.AbstractAdRequestBuilder;
import defpackage.e03;
import defpackage.fu;
import defpackage.h83;
import defpackage.jj1;
import defpackage.li3;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class AbstractAdRequestBuilder<T extends AbstractAdRequestBuilder<T>> {
    protected final h83 zza;

    public AbstractAdRequestBuilder() {
        h83 h83Var = new h83();
        this.zza = h83Var;
        h83Var.d.add(AdRequest.DEVICE_ID_EMULATOR);
    }

    @Deprecated
    public T addCustomEventExtrasBundle(Class<? extends fu> cls, Bundle bundle) {
        Bundle bundle2 = this.zza.b;
        if (bundle2.getBundle("com.google.android.gms.ads.mediation.customevent.CustomEventAdapter") == null) {
            bundle2.putBundle("com.google.android.gms.ads.mediation.customevent.CustomEventAdapter", new Bundle());
        }
        Bundle bundle3 = bundle2.getBundle("com.google.android.gms.ads.mediation.customevent.CustomEventAdapter");
        e03.g(bundle3);
        bundle3.putBundle(cls.getName(), bundle);
        return (T) self();
    }

    public T addCustomTargeting(String str, List<String> list) {
        if (list != null) {
            for (String str2 : list) {
                if (!TextUtils.isEmpty(str2) && str2.contains(",")) {
                    li3.e("Value " + str2 + " contains invalid character ',' (comma). The server will parse it as a list of comma-separated values.");
                }
            }
            this.zza.e.putString(str, TextUtils.join(",", list));
        }
        return (T) self();
    }

    public T addKeyword(String str) {
        this.zza.a.add(str);
        return (T) self();
    }

    public T addNetworkExtrasBundle(Class<Object> cls, Bundle bundle) {
        this.zza.b.putBundle(cls.getName(), bundle);
        if (cls.equals(AdMobAdapter.class) && bundle.getBoolean("_emulatorLiveAds")) {
            this.zza.d.remove(AdRequest.DEVICE_ID_EMULATOR);
        }
        return (T) self();
    }

    public abstract T self();

    public T setAdString(String str) {
        this.zza.l = str;
        return (T) self();
    }

    public T setContentUrl(String str) {
        e03.h(str, "Content URL must be non-null.");
        if (TextUtils.isEmpty(str)) {
            jj1.h("Content URL must be non-empty.");
            return null;
        }
        int length = str.length();
        e03.c(length <= 512, "Content URL must not exceed %d in length.  Provided length was %d.", 512, Integer.valueOf(str.length()));
        this.zza.g = str;
        return (T) self();
    }

    public T setHttpTimeoutMillis(int i) {
        this.zza.m = i;
        return (T) self();
    }

    public T setNeighboringContentUrls(List<String> list) {
        if (list == null) {
            li3.e("neighboring content URLs list should not be null");
            return (T) self();
        }
        ArrayList arrayList = this.zza.h;
        arrayList.clear();
        for (String str : list) {
            if (TextUtils.isEmpty(str)) {
                li3.e("neighboring content URL should not be null or empty");
            } else {
                arrayList.add(str);
            }
        }
        return (T) self();
    }

    public T setRequestAgent(String str) {
        this.zza.i = str;
        return (T) self();
    }

    @Deprecated
    public final AbstractAdRequestBuilder zza(String str) {
        this.zza.d.add(str);
        return self();
    }

    @Deprecated
    public final AbstractAdRequestBuilder zzb(boolean z) {
        this.zza.k = z;
        return self();
    }

    public final AbstractAdRequestBuilder zzc(Bundle bundle) {
        this.zza.b.putAll(bundle);
        return self();
    }

    @Deprecated
    public final AbstractAdRequestBuilder zzd(boolean z) {
        this.zza.j = z ? 1 : 0;
        return self();
    }

    public T addCustomTargeting(String str, String str2) {
        if (!TextUtils.isEmpty(str2) && str2.contains(",")) {
            li3.e("Value " + str2 + " contains invalid character ',' (comma). The server will parse it as a list of comma-separated values.");
        }
        this.zza.e.putString(str, str2);
        return (T) self();
    }
}

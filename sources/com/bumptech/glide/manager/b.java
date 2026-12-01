package com.bumptech.glide.manager;

import android.content.Context;
import androidx.fragment.app.FragmentManager;
import com.bumptech.glide.Glide;
import com.bumptech.glide.RequestManager;
import com.bumptech.glide.util.Util;
import defpackage.g9;
import defpackage.vr0;
import defpackage.yr0;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b {
    public final HashMap a = new HashMap();
    public final RequestManagerRetriever.RequestManagerFactory b;

    public b(RequestManagerRetriever.RequestManagerFactory requestManagerFactory) {
        this.b = requestManagerFactory;
    }

    public final RequestManager a(Context context, Glide glide, androidx.lifecycle.Lifecycle lifecycle, FragmentManager fragmentManager, boolean z) {
        Util.assertMainThread();
        Util.assertMainThread();
        HashMap map = this.a;
        RequestManager requestManager = (RequestManager) map.get(lifecycle);
        if (requestManager != null) {
            return requestManager;
        }
        vr0 vr0Var = new vr0(lifecycle);
        RequestManager requestManagerA = this.b.a(glide, vr0Var, new g9(this, fragmentManager, (byte) 15, false), context);
        map.put(lifecycle, requestManagerA);
        vr0Var.d(new yr0(this, lifecycle));
        if (z) {
            requestManagerA.onStart();
        }
        return requestManagerA;
    }
}

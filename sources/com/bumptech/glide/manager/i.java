package com.bumptech.glide.manager;

import android.content.Context;
import android.os.Build;
import com.bumptech.glide.util.GlideSuppliers;
import defpackage.uv1;
import defpackage.vv1;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i {
    public static volatile i d;
    public final vv1 a;
    public final HashSet b = new HashSet();
    public boolean c;

    public i(Context context) {
        GlideSuppliers.GlideSupplier glideSupplierMemorize = GlideSuppliers.memorize(new uv1(context));
        d dVar = new d(this);
        this.a = Build.VERSION.SDK_INT >= 24 ? new f(glideSupplierMemorize, dVar) : new h(context, glideSupplierMemorize, dVar);
    }

    public static i a(Context context) {
        if (d == null) {
            synchronized (i.class) {
                try {
                    if (d == null) {
                        d = new i(context.getApplicationContext());
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        return d;
    }
}

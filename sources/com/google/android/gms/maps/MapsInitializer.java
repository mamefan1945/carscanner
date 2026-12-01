package com.google.android.gms.maps;

import android.content.Context;
import android.os.Parcel;
import android.os.RemoteException;
import android.util.Log;
import defpackage.bg3;
import defpackage.e03;
import defpackage.h03;
import defpackage.h73;
import defpackage.m81;
import defpackage.qf;
import defpackage.qz2;
import defpackage.tp;
import defpackage.xg0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MapsInitializer {
    public static boolean a = false;
    public static Renderer b = Renderer.LEGACY;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Renderer {
        public static final Renderer LATEST;

        @Deprecated
        public static final Renderer LEGACY;
        public static final /* synthetic */ Renderer[] a;

        static {
            Renderer renderer = new Renderer("LEGACY", 0);
            LEGACY = renderer;
            Renderer renderer2 = new Renderer("LATEST", 1);
            LATEST = renderer2;
            a = new Renderer[]{renderer, renderer2};
        }

        public static Renderer valueOf(String str) {
            return (Renderer) Enum.valueOf(Renderer.class, str);
        }

        public static Renderer[] values() {
            return (Renderer[]) a.clone();
        }
    }

    private MapsInitializer() {
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0051  */
    public static synchronized int initialize(Context context, Renderer renderer, OnMapsSdkInitializedCallback onMapsSdkInitializedCallback) {
        e03.h(context, "Context is null");
        Log.d("MapsInitializer", "preferredRenderer: ".concat(String.valueOf(renderer)));
        if (!a) {
            try {
                h73 h73VarA = h03.a(context, renderer);
                try {
                    CameraUpdateFactory.zza(h73VarA.s1());
                    bg3 bg3VarU1 = h73VarA.u1();
                    if (qf.a == null) {
                        e03.h(bg3VarU1, "delegate must not be null");
                        qf.a = bg3VarU1;
                    }
                    int i = 1;
                    a = true;
                    if (renderer == null) {
                        i = 0;
                    } else {
                        int iOrdinal = renderer.ordinal();
                        if (iOrdinal != 0) {
                            if (iOrdinal != 1) {
                                i = 0;
                            } else {
                                i = 2;
                            }
                        }
                    }
                    try {
                        Parcel parcelH1 = h73VarA.h1(h73VarA.i1(), 9);
                        int i2 = parcelH1.readInt();
                        parcelH1.recycle();
                        if (i2 == 2) {
                            b = Renderer.LATEST;
                        }
                        m81 m81Var = new m81(context);
                        Parcel parcelI1 = h73VarA.i1();
                        qz2.d(parcelI1, m81Var);
                        parcelI1.writeInt(i);
                        h73VarA.l1(parcelI1, 10);
                    } catch (RemoteException e) {
                        Log.e("MapsInitializer", "Failed to retrieve renderer type or log initialization.", e);
                    }
                    Log.d("MapsInitializer", "loadedRenderer: ".concat(String.valueOf(b)));
                    if (onMapsSdkInitializedCallback != null) {
                        onMapsSdkInitializedCallback.onMapsSdkInitialized(b);
                    }
                } catch (RemoteException e2) {
                    throw new tp(e2);
                }
            } catch (xg0 e3) {
                return e3.errorCode;
            }
        } else if (onMapsSdkInitializedCallback != null) {
            onMapsSdkInitializedCallback.onMapsSdkInitialized(b);
        }
        return 0;
    }

    public static synchronized int initialize(Context context) {
        return initialize(context, null, null);
    }
}

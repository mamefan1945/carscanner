package com.google.android.gms.maps;

import android.content.Context;
import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import android.os.StrictMode;
import android.util.AttributeSet;
import android.widget.FrameLayout;
import defpackage.ao;
import defpackage.e03;
import defpackage.ik2;
import defpackage.pn2;
import defpackage.qz2;
import defpackage.ug3;
import defpackage.ui2;
import defpackage.uj2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MapView extends FrameLayout {
    public final pn2 a;

    public MapView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.a = new pn2(this, context, GoogleMapOptions.createFromAttributes(context, attributeSet));
        setClickable(true);
    }

    public void getMapAsync(OnMapReadyCallback onMapReadyCallback) {
        e03.e("getMapAsync() must be called on the main thread");
        e03.h(onMapReadyCallback, "callback must not be null.");
        pn2 pn2Var = this.a;
        ao aoVar = pn2Var.a;
        if (aoVar != null) {
            aoVar.m(onMapReadyCallback);
        } else {
            pn2Var.h.add(onMapReadyCallback);
        }
    }

    public void onCreate(Bundle bundle) {
        StrictMode.ThreadPolicy threadPolicy = StrictMode.getThreadPolicy();
        StrictMode.setThreadPolicy(new StrictMode.ThreadPolicy.Builder(threadPolicy).permitAll().build());
        try {
            pn2 pn2Var = this.a;
            pn2Var.getClass();
            pn2Var.c(bundle, new uj2(pn2Var, bundle));
            if (pn2Var.a == null) {
                pn2.a(this);
            }
        } finally {
            StrictMode.setThreadPolicy(threadPolicy);
        }
    }

    public void onDestroy() {
        pn2 pn2Var = this.a;
        ao aoVar = pn2Var.a;
        if (aoVar == null) {
            pn2Var.b(1);
            return;
        }
        try {
            ug3 ug3Var = (ug3) aoVar.c;
            ug3Var.l1(ug3Var.i1(), 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void onEnterAmbient(Bundle bundle) {
        e03.e("onEnterAmbient() must be called on the main thread");
        ao aoVar = this.a.a;
        if (aoVar != null) {
            try {
                Bundle bundle2 = new Bundle();
                e03.M(bundle, bundle2);
                ug3 ug3Var = (ug3) aoVar.c;
                Parcel parcelI1 = ug3Var.i1();
                qz2.c(parcelI1, bundle2);
                ug3Var.l1(parcelI1, 10);
                e03.M(bundle2, bundle);
            } catch (RemoteException e) {
                ui2.g(e);
            }
        }
    }

    public void onExitAmbient() {
        e03.e("onExitAmbient() must be called on the main thread");
        ao aoVar = this.a.a;
        if (aoVar != null) {
            try {
                ug3 ug3Var = (ug3) aoVar.c;
                ug3Var.l1(ug3Var.i1(), 11);
            } catch (RemoteException e) {
                ui2.g(e);
            }
        }
    }

    public void onLowMemory() {
        ao aoVar = this.a.a;
        if (aoVar != null) {
            try {
                ug3 ug3Var = (ug3) aoVar.c;
                ug3Var.l1(ug3Var.i1(), 6);
            } catch (RemoteException e) {
                ui2.g(e);
            }
        }
    }

    public void onPause() {
        pn2 pn2Var = this.a;
        ao aoVar = pn2Var.a;
        if (aoVar == null) {
            pn2Var.b(5);
            return;
        }
        try {
            ug3 ug3Var = (ug3) aoVar.c;
            ug3Var.l1(ug3Var.i1(), 4);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void onResume() {
        pn2 pn2Var = this.a;
        pn2Var.getClass();
        pn2Var.c(null, new ik2(pn2Var, (byte) 1));
    }

    public void onSaveInstanceState(Bundle bundle) {
        pn2 pn2Var = this.a;
        ao aoVar = pn2Var.a;
        if (aoVar == null) {
            Bundle bundle2 = pn2Var.b;
            if (bundle2 != null) {
                bundle.putAll(bundle2);
                return;
            }
            return;
        }
        try {
            Bundle bundle3 = new Bundle();
            e03.M(bundle, bundle3);
            ug3 ug3Var = (ug3) aoVar.c;
            Parcel parcelI1 = ug3Var.i1();
            qz2.c(parcelI1, bundle3);
            Parcel parcelH1 = ug3Var.h1(parcelI1, 7);
            if (parcelH1.readInt() != 0) {
                bundle3.readFromParcel(parcelH1);
            }
            parcelH1.recycle();
            e03.M(bundle3, bundle);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void onStart() {
        pn2 pn2Var = this.a;
        pn2Var.getClass();
        pn2Var.c(null, new ik2(pn2Var, (byte) 0));
    }

    public void onStop() {
        pn2 pn2Var = this.a;
        ao aoVar = pn2Var.a;
        if (aoVar == null) {
            pn2Var.b(4);
            return;
        }
        try {
            ug3 ug3Var = (ug3) aoVar.c;
            ug3Var.l1(ug3Var.i1(), 13);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public MapView(Context context) {
        super(context);
        this.a = new pn2(this, context, null);
        setClickable(true);
    }

    public MapView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.a = new pn2(this, context, GoogleMapOptions.createFromAttributes(context, attributeSet));
        setClickable(true);
    }

    public MapView(Context context, GoogleMapOptions googleMapOptions) {
        super(context);
        this.a = new pn2(this, context, googleMapOptions);
        setClickable(true);
    }
}

package com.google.android.gms.ads.nativead;

import android.content.Context;
import android.os.Parcel;
import android.os.RemoteException;
import android.util.AttributeSet;
import android.widget.FrameLayout;
import android.widget.ImageView;
import defpackage.jy0;
import defpackage.li3;
import defpackage.m81;
import defpackage.rt2;
import defpackage.sq2;
import defpackage.uz2;
import defpackage.vr2;
import defpackage.vt2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MediaView extends FrameLayout {
    public boolean a;
    public ImageView.ScaleType b;
    public boolean c;
    public vr2 d;
    public uz2 e;

    public MediaView(Context context) {
        super(context);
    }

    public final synchronized void a(uz2 uz2Var) {
        try {
            this.e = uz2Var;
            if (this.c) {
                ImageView.ScaleType scaleType = this.b;
                rt2 rt2Var = uz2Var.zza.b;
                if (rt2Var != null && scaleType != null) {
                    try {
                        rt2Var.e0(new m81(scaleType));
                    } catch (RemoteException e) {
                        li3.d("Unable to call setMediaViewImageScaleType on delegate", e);
                    }
                }
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    public jy0 getMediaContent() {
        return null;
    }

    public void setImageScaleType(ImageView.ScaleType scaleType) {
        rt2 rt2Var;
        this.c = true;
        this.b = scaleType;
        uz2 uz2Var = this.e;
        if (uz2Var == null || (rt2Var = uz2Var.zza.b) == null || scaleType == null) {
            return;
        }
        try {
            rt2Var.e0(new m81(scaleType));
        } catch (RemoteException e) {
            li3.d("Unable to call setMediaViewImageScaleType on delegate", e);
        }
    }

    public void setMediaContent(jy0 jy0Var) {
        rt2 rt2Var;
        boolean z = true;
        this.a = true;
        vr2 vr2Var = this.d;
        if (vr2Var != null && (rt2Var = vr2Var.zza.b) != null) {
            try {
                rt2Var.x0();
            } catch (RemoteException e) {
                li3.d("Unable to call setMediaContent on delegate", e);
            }
        }
        if (jy0Var == null) {
            return;
        }
        try {
            vt2 vt2VarA = jy0Var.a();
            if (vt2VarA != null) {
                if (!jy0Var.b()) {
                    if (jy0Var.zzb()) {
                        m81 m81Var = new m81(this);
                        Parcel parcelI1 = vt2VarA.i1();
                        sq2.e(parcelI1, m81Var);
                        Parcel parcelM1 = vt2VarA.m1(parcelI1, 17);
                        if (parcelM1.readInt() == 0) {
                            z = false;
                        }
                        parcelM1.recycle();
                    }
                    removeAllViews();
                }
                m81 m81Var2 = new m81(this);
                Parcel parcelI2 = vt2VarA.i1();
                sq2.e(parcelI2, m81Var2);
                Parcel parcelM2 = vt2VarA.m1(parcelI2, 10);
                if (parcelM2.readInt() == 0) {
                    z = false;
                }
                parcelM2.recycle();
                if (z) {
                    return;
                }
                removeAllViews();
            }
        } catch (RemoteException e2) {
            removeAllViews();
            li3.d("", e2);
        }
    }

    public MediaView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
    }

    public MediaView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
    }

    public MediaView(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
    }
}

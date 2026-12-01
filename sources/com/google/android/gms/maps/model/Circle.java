package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.ai3;
import defpackage.e03;
import defpackage.m81;
import defpackage.qf;
import defpackage.qz2;
import defpackage.sg3;
import defpackage.ui2;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Circle {
    public final ai3 a;

    public Circle(ai3 ai3Var) {
        e03.g(ai3Var);
        this.a = ai3Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof Circle)) {
            return false;
        }
        try {
            ai3 ai3Var = this.a;
            ai3 ai3Var2 = ((Circle) obj).a;
            sg3 sg3Var = (sg3) ai3Var;
            Parcel parcelI1 = sg3Var.i1();
            qz2.d(parcelI1, ai3Var2);
            Parcel parcelH1 = sg3Var.h1(parcelI1, 17);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public LatLng getCenter() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 4);
            LatLng latLng = (LatLng) qz2.a(parcelH1, LatLng.CREATOR);
            parcelH1.recycle();
            return latLng;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public int getFillColor() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 12);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public String getId() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 2);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public double getRadius() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 6);
            double d = parcelH1.readDouble();
            parcelH1.recycle();
            return d;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0.0d;
        }
    }

    public int getStrokeColor() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 10);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public List<PatternItem> getStrokePattern() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 22);
            ArrayList arrayListCreateTypedArrayList = parcelH1.createTypedArrayList(PatternItem.CREATOR);
            parcelH1.recycle();
            return PatternItem.a(arrayListCreateTypedArrayList);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getStrokeWidth() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 8);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public Object getTag() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 24);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            return m81.l1(iObjectWrapperK1);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getZIndex() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 14);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public final int hashCode() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 18);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public boolean isClickable() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 20);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isVisible() {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelH1 = sg3Var.h1(sg3Var.i1(), 16);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public void remove() {
        try {
            sg3 sg3Var = (sg3) this.a;
            sg3Var.l1(sg3Var.i1(), 1);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setCenter(LatLng latLng) {
        try {
            e03.h(latLng, "center must not be null.");
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            qz2.c(parcelI1, latLng);
            sg3Var.l1(parcelI1, 3);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setClickable(boolean z) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            sg3Var.l1(parcelI1, 19);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setFillColor(int i) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            parcelI1.writeInt(i);
            sg3Var.l1(parcelI1, 11);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setRadius(double d) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            parcelI1.writeDouble(d);
            sg3Var.l1(parcelI1, 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStrokeColor(int i) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            parcelI1.writeInt(i);
            sg3Var.l1(parcelI1, 9);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStrokePattern(List<PatternItem> list) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            parcelI1.writeTypedList(list);
            sg3Var.l1(parcelI1, 21);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStrokeWidth(float f) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            parcelI1.writeFloat(f);
            sg3Var.l1(parcelI1, 7);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTag(Object obj) {
        try {
            ai3 ai3Var = this.a;
            m81 m81Var = new m81(obj);
            sg3 sg3Var = (sg3) ai3Var;
            Parcel parcelI1 = sg3Var.i1();
            qz2.d(parcelI1, m81Var);
            sg3Var.l1(parcelI1, 23);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setVisible(boolean z) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            sg3Var.l1(parcelI1, 15);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZIndex(float f) {
        try {
            sg3 sg3Var = (sg3) this.a;
            Parcel parcelI1 = sg3Var.i1();
            parcelI1.writeFloat(f);
            sg3Var.l1(parcelI1, 13);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}

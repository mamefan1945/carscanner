package com.google.android.gms.location;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.eo2;
import defpackage.jj1;
import defpackage.p5;
import defpackage.qf;
import java.util.Arrays;
import org.checkerframework.dataflow.qual.Pure;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DeviceOrientation extends AbstractSafeParcelable {
    public static final Parcelable.Creator<DeviceOrientation> CREATOR = new eo2(22);
    public final float[] a;
    public final float b;
    public final float c;
    public final long d;
    public final byte e;
    public final float f;
    public final float g;

    public DeviceOrientation(float[] fArr, float f, float f2, long j, byte b, float f3, float f4) {
        if (!(fArr != null && fArr.length == 4)) {
            jj1.h("Input attitude array should be of length 4.");
            throw null;
        }
        if (!((Float.isNaN(fArr[0]) || Float.isNaN(fArr[1]) || Float.isNaN(fArr[2]) || Float.isNaN(fArr[3])) ? false : true)) {
            jj1.h("Input attitude cannot contain NaNs.");
            throw null;
        }
        if (f < qf.HUE_RED || f >= 360.0f) {
            p5.g();
            throw null;
        }
        if (f2 < qf.HUE_RED || f2 > 180.0f) {
            p5.g();
            throw null;
        }
        if (f4 < qf.HUE_RED || f4 > 180.0f) {
            p5.g();
            throw null;
        }
        if (j < 0) {
            p5.g();
            throw null;
        }
        this.a = fArr;
        this.b = f;
        this.c = f2;
        this.f = f3;
        this.g = f4;
        this.d = j;
        this.e = (byte) (((byte) (((byte) (b | 16)) | 4)) | 8);
    }

    public final boolean equals(Object obj) {
        if (this != obj) {
            if (obj instanceof DeviceOrientation) {
                DeviceOrientation deviceOrientation = (DeviceOrientation) obj;
                byte b = this.e;
                boolean z = ((b & 32) != 0) == ((deviceOrientation.e & 32) != 0) && ((b & 32) == 0 || Float.compare(this.f, deviceOrientation.f) == 0);
                boolean z2 = hasConservativeHeadingErrorDegrees() == deviceOrientation.hasConservativeHeadingErrorDegrees() && (!hasConservativeHeadingErrorDegrees() || Float.compare(getConservativeHeadingErrorDegrees(), deviceOrientation.getConservativeHeadingErrorDegrees()) == 0);
                if (Float.compare(this.b, deviceOrientation.b) != 0 || Float.compare(this.c, deviceOrientation.c) != 0 || !z || !z2 || this.d != deviceOrientation.d || !Arrays.equals(this.a, deviceOrientation.a)) {
                }
            }
            return false;
        }
        return true;
    }

    @Pure
    public float[] getAttitude() {
        return (float[]) this.a.clone();
    }

    @Pure
    public float getConservativeHeadingErrorDegrees() {
        return this.g;
    }

    @Pure
    public long getElapsedRealtimeNs() {
        return this.d;
    }

    @Pure
    public float getHeadingDegrees() {
        return this.b;
    }

    @Pure
    public float getHeadingErrorDegrees() {
        return this.c;
    }

    @Pure
    public boolean hasConservativeHeadingErrorDegrees() {
        return (this.e & 64) != 0;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Float.valueOf(this.b), Float.valueOf(this.c), Float.valueOf(this.g), Long.valueOf(this.d), this.a, Byte.valueOf(this.e)});
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("DeviceOrientation[attitude=");
        sb.append(Arrays.toString(this.a));
        sb.append(", headingDegrees=");
        sb.append(this.b);
        sb.append(", headingErrorDegrees=");
        sb.append(this.c);
        if (hasConservativeHeadingErrorDegrees()) {
            sb.append(", conservativeHeadingErrorDegrees=");
            sb.append(this.g);
        }
        sb.append(", elapsedRealtimeNs=");
        sb.append(this.d);
        sb.append(']');
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        float[] attitude = getAttitude();
        if (attitude != null) {
            int iZ2 = aj2.z(parcel, 1);
            parcel.writeFloatArray(attitude);
            aj2.A(parcel, iZ2);
        }
        float headingDegrees = getHeadingDegrees();
        aj2.x(parcel, 4, 4);
        parcel.writeFloat(headingDegrees);
        float headingErrorDegrees = getHeadingErrorDegrees();
        aj2.x(parcel, 5, 4);
        parcel.writeFloat(headingErrorDegrees);
        long elapsedRealtimeNs = getElapsedRealtimeNs();
        aj2.x(parcel, 6, 8);
        parcel.writeLong(elapsedRealtimeNs);
        aj2.x(parcel, 7, 4);
        parcel.writeInt(this.e);
        aj2.x(parcel, 8, 4);
        parcel.writeFloat(this.f);
        float conservativeHeadingErrorDegrees = getConservativeHeadingErrorDegrees();
        aj2.x(parcel, 9, 4);
        parcel.writeFloat(conservativeHeadingErrorDegrees);
        aj2.A(parcel, iZ);
    }
}

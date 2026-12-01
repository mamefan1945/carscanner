package defpackage;

import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class kr2 {
    public static int a(int i, int i2, int i3) {
        return y83.c(i) + i2 + i3;
    }

    public static int b(int i, int i2, int i3, int i4) {
        return y83.c(i) + i2 + i3 + i4;
    }

    public static IObjectWrapper c(Parcel parcel) {
        IObjectWrapper iObjectWrapperK1 = m81.k1(parcel.readStrongBinder());
        parcel.recycle();
        return iObjectWrapperK1;
    }

    public static int d(int i, int i2, int i3) {
        return jj3.b(i) + i2 + i3;
    }

    public static int e(int i, int i2, int i3, int i4) {
        return jj3.b(i) + i2 + i3 + i4;
    }
}

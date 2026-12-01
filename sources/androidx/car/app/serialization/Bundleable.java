package androidx.car.app.serialization;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.util.ArrayMap;
import android.util.Log;
import defpackage.qh;
import defpackage.th;
import defpackage.vh;
import java.util.ArrayDeque;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Bundleable implements Parcelable {
    public static final Parcelable.Creator<Bundleable> CREATOR = new qh(0);
    public final Bundle a;

    public Bundleable(Object obj) {
        ArrayMap arrayMap = vh.a;
        String strI = vh.i(obj.getClass());
        if (Log.isLoggable("CarApp.Bun", 3)) {
            Log.d("CarApp.Bun", "Bundling ".concat(strI));
        }
        this.a = vh.o(obj, strI, new th(null, "", new ArrayDeque()));
    }

    public static Bundleable create(Object obj) {
        return new Bundleable(obj);
    }

    @Override // android.os.Parcelable
    public int describeContents() {
        return 0;
    }

    public Object get() {
        ArrayMap arrayMap = vh.a;
        boolean zIsLoggable = Log.isLoggable("CarApp.Bun", 3);
        Bundle bundle = this.a;
        if (zIsLoggable) {
            String str = (String) vh.b.get(Integer.valueOf(bundle.getInt("tag_class_type")));
            if (str == null) {
                str = "unknown";
            }
            Log.d("CarApp.Bun", "Unbundling ".concat(str));
        }
        return vh.f(bundle, new th(null, "", new ArrayDeque()));
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeBundle(this.a);
    }

    public Bundleable(Bundle bundle) {
        this.a = bundle;
    }
}

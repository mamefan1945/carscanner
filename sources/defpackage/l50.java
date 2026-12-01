package defpackage;

import android.content.res.TypedArray;
import android.util.SparseArray;
import com.google.android.material.textfield.b;
import java.util.ArrayList;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l50 {
    public int a;
    public int b;
    public final Cloneable c;
    public final Object d;

    public l50(HashMap map) {
        this.c = map;
        this.d = new ArrayList(map.keySet());
        for (Integer num : map.values()) {
            this.a = num.intValue() + this.a;
        }
    }

    public l50(b bVar, a32 a32Var) {
        this.c = new SparseArray();
        this.d = bVar;
        int i = di1.TextInputLayout_endIconDrawable;
        TypedArray typedArray = a32Var.b;
        this.a = typedArray.getResourceId(i, 0);
        this.b = typedArray.getResourceId(di1.TextInputLayout_passwordToggleDrawable, 0);
    }
}

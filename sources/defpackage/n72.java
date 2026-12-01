package defpackage;

import android.content.Context;
import android.content.res.Resources;
import android.graphics.Typeface;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import java.io.File;
import java.util.List;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class n72 {
    public n72() {
        new ConcurrentHashMap();
    }

    public static bc0 e(bc0[] bc0VarArr, int i) {
        int i2 = (i & 1) == 0 ? 400 : TypedValues.TransitionType.TYPE_DURATION;
        boolean z = (i & 2) != 0;
        bc0 bc0Var = null;
        int i3 = Integer.MAX_VALUE;
        for (bc0 bc0Var2 : bc0VarArr) {
            int iAbs = (Math.abs(bc0Var2.c - i2) * 2) + (bc0Var2.d == z ? 0 : 1);
            if (bc0Var == null || i3 > iAbs) {
                bc0Var = bc0Var2;
                i3 = iAbs;
            }
        }
        return bc0Var;
    }

    public abstract Typeface a(Context context, wb0 wb0Var, Resources resources, int i);

    public abstract Typeface b(Context context, bc0[] bc0VarArr, int i);

    public Typeface c(Context context, List list, int i) {
        throw new IllegalStateException("createFromFontInfoWithFallback must only be called on API 29+");
    }

    public Typeface d(Context context, Resources resources, int i, String str, int i2) {
        File fileC = o72.c(context);
        if (fileC == null) {
            return null;
        }
        try {
            if (o72.a(fileC, resources, i)) {
                return Typeface.createFromFile(fileC.getPath());
            }
            return null;
        } catch (RuntimeException unused) {
            return null;
        } finally {
            fileC.delete();
        }
    }
}

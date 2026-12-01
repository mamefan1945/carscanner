package defpackage;

import android.content.Context;
import android.content.pm.ApplicationInfo;
import android.content.pm.PackageInfo;
import android.content.pm.Signature;
import android.content.pm.SigningInfo;
import android.graphics.Canvas;
import android.os.Build;
import android.util.Log;
import android.view.View;
import androidx.core.view.ViewCompat;
import androidx.recyclerview.widget.ItemTouchUIUtil;
import androidx.recyclerview.widget.RecyclerView;
import com.bumptech.glide.manager.Lifecycle;
import com.bumptech.glide.manager.LifecycleListener;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bh0 implements ItemTouchUIUtil, n12, nk3, Lifecycle {
    public static bh0 a;
    public static final bh0 b = new bh0();
    public static final bh0 c = new bh0();
    public static final bh0 d = new bh0();
    public static final bh0 e = new bh0();
    public static final bh0 f = new bh0();
    public static final bh0 g = new bh0();
    public static final bh0 h = new bh0();
    public static final bh0 i = new bh0();
    public static final bh0 j = new bh0();
    public static final bh0 k = new bh0();
    public static final bh0 l = new bh0();
    public static final bh0 m = new bh0();
    public static final bh0 n = new bh0();
    public static final bh0 o = new bh0();
    public static final bh0 p = new bh0();
    public static final bh0 q = new bh0();
    public static final bh0 r = new bh0();
    public static final bh0 s = new bh0();
    public static final bh0 t = new bh0();
    public static final bh0 u = new bh0();
    public static final bh0 v = new bh0();
    public static final bh0 w = new bh0();
    public static final bh0 x = new bh0();
    public static final bh0 y = new bh0();
    public static final bh0 z = new bh0();
    public static final bh0 A = new bh0();
    public static final bh0 B = new bh0();
    public static final bh0 C = new bh0();

    public static void f(Context context) {
        e03.g(context);
        synchronized (bh0.class) {
            try {
                if (a == null) {
                    mi3.a(context);
                    bh0 bh0Var = new bh0();
                    context.getApplicationContext();
                    a = bh0Var;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static final boolean g(PackageInfo packageInfo) {
        ApplicationInfo applicationInfo;
        vn2 vn2Var;
        int i2;
        if (packageInfo != null) {
            boolean z2 = (("com.android.vending".equals(packageInfo.packageName) || "com.google.android.gms".equals(packageInfo.packageName)) && ((applicationInfo = packageInfo.applicationInfo) == null || (applicationInfo.flags & 129) == 0)) ? false : true;
            try {
                vn2 vn2Var2 = z2 ? ci3.c : ci3.b;
                int i3 = Build.VERSION.SDK_INT;
                if (i3 < 28) {
                    Signature[] signatureArr = packageInfo.signatures;
                    byte[] byteArray = null;
                    if (signatureArr != null && signatureArr.length == 1) {
                        byteArray = signatureArr[0].toByteArray();
                    }
                    if (byteArray != null) {
                        rm2 rm2Var = in2.e;
                        Object[] objArr = {byteArray};
                        pw2.t(1, objArr);
                        vn2Var = new vn2(1, objArr);
                    } else {
                        rm2 rm2Var2 = in2.e;
                        vn2Var = vn2.h;
                    }
                } else {
                    if (i3 < 28) {
                        throw new IllegalStateException();
                    }
                    SigningInfo signingInfo = packageInfo.signingInfo;
                    if (signingInfo == null || signingInfo.hasMultipleSigners() || signingInfo.getSigningCertificateHistory() == null) {
                        rm2 rm2Var3 = in2.e;
                        vn2Var = vn2.h;
                    } else {
                        rm2 rm2Var4 = in2.e;
                        Object[] objArrCopyOf = new Object[4];
                        Signature[] signingCertificateHistory = signingInfo.getSigningCertificateHistory();
                        int length = signingCertificateHistory.length;
                        int i4 = 0;
                        int i5 = 0;
                        while (i4 < length) {
                            byte[] byteArray2 = signingCertificateHistory[i4].toByteArray();
                            byteArray2.getClass();
                            int length2 = objArrCopyOf.length;
                            int i6 = i5 + 1;
                            if (i6 < 0) {
                                throw new IllegalArgumentException("cannot store more than Integer.MAX_VALUE elements");
                            }
                            if (i6 <= length2) {
                                i2 = length2;
                            } else {
                                i2 = (length2 >> 1) + length2 + 1;
                                if (i2 < i6) {
                                    int iHighestOneBit = Integer.highestOneBit(i5);
                                    i2 = iHighestOneBit + iHighestOneBit;
                                }
                                if (i2 < 0) {
                                    i2 = Integer.MAX_VALUE;
                                }
                            }
                            if (i2 > length2) {
                                objArrCopyOf = Arrays.copyOf(objArrCopyOf, i2);
                            }
                            objArrCopyOf[i5] = byteArray2;
                            i4++;
                            i5 = i6;
                        }
                        vn2Var = i5 == 0 ? vn2.h : new vn2(i5, objArrCopyOf);
                    }
                }
                if (vn2Var.isEmpty()) {
                    throw new IllegalArgumentException("Unable to obtain package certificate history.");
                }
                in2 in2VarK = vn2Var.k();
                int size = in2VarK.size();
                int i7 = 0;
                while (i7 < size) {
                    byte[] bArr = (byte[]) in2VarK.get(i7);
                    rm2 rm2VarM = vn2Var2.listIterator(0);
                    do {
                        int i8 = i7 + 1;
                        if (!rm2VarM.hasNext()) {
                            i7 = i8;
                        }
                    } while (!Arrays.equals(bArr, (byte[]) rm2VarM.next()));
                    return true;
                }
            } catch (IllegalArgumentException unused) {
                Log.i("GoogleSignatureVerifier", "package info is not set correctly");
                if ((z2 ? h(packageInfo, ci3.a) : h(packageInfo, ci3.a[0])) == null) {
                    return false;
                }
            }
        }
        return false;
    }

    public static cf3 h(PackageInfo packageInfo, cf3... cf3VarArr) {
        Signature[] signatureArr = packageInfo.signatures;
        if (signatureArr != null) {
            if (signatureArr.length != 1) {
                Log.w("GoogleSignatureVerifier", "Package has more than one signature.");
                return null;
            }
            ag3 ag3Var = new ag3(packageInfo.signatures[0].toByteArray());
            for (int i2 = 0; i2 < cf3VarArr.length; i2++) {
                if (cf3VarArr[i2].equals(ag3Var)) {
                    return cf3VarArr[i2];
                }
            }
        }
        return null;
    }

    /* JADX WARN: Code duplicated, block: B:12:0x0020  */
    @Override // defpackage.n12
    public int a(CharSequence charSequence, int i2) {
        int i3 = 0;
        i3 = 2;
        for (int i4 = 0; i4 < i2 && i3 == 2; i4++) {
            byte directionality = Character.getDirectionality(charSequence.charAt(i4));
            m12 m12Var = q12.LTR;
            if (directionality == 0) {
                i3 = 1;
                continue;
            } else if (directionality != 1 && directionality != 2) {
                switch (directionality) {
                    case 14:
                    case 15:
                        i3 = 1;
                        continue;
                    case 16:
                    case 17:
                        break;
                    default:
                        i3 = 2;
                        continue;
                }
            }
        }
        return i3;
    }

    @Override // defpackage.nk3
    /* JADX INFO: renamed from: b */
    public uk3 mo73b(Class cls) {
        if (!vj3.class.isAssignableFrom(cls)) {
            jj1.h("Unsupported message type: ".concat(cls.getName()));
            return null;
        }
        try {
            return (uk3) vj3.h(cls.asSubclass(vj3.class)).f(3);
        } catch (Exception e2) {
            oc1.g("Unable to get message info for ".concat(cls.getName()), e2);
            return null;
        }
    }

    @Override // defpackage.nk3
    public boolean c(Class cls) {
        return vj3.class.isAssignableFrom(cls);
    }

    @Override // androidx.recyclerview.widget.ItemTouchUIUtil
    public void clearView(View view) {
        int i2 = kg1.item_touch_helper_previous_elevation;
        Object tag = view.getTag(i2);
        if (tag instanceof Float) {
            ViewCompat.setElevation(view, ((Float) tag).floatValue());
        }
        view.setTag(i2, null);
        view.setTranslationX(qf.HUE_RED);
        view.setTranslationY(qf.HUE_RED);
    }

    @Override // com.bumptech.glide.manager.Lifecycle
    public void d(LifecycleListener lifecycleListener) {
        lifecycleListener.onStart();
    }

    @Override // androidx.recyclerview.widget.ItemTouchUIUtil
    public void onDraw(Canvas canvas, RecyclerView recyclerView, View view, float f2, float f3, int i2, boolean z2) {
        if (z2 && view.getTag(kg1.item_touch_helper_previous_elevation) == null) {
            Float fValueOf = Float.valueOf(ViewCompat.getElevation(view));
            int childCount = recyclerView.getChildCount();
            float f4 = qf.HUE_RED;
            for (int i3 = 0; i3 < childCount; i3++) {
                View childAt = recyclerView.getChildAt(i3);
                if (childAt != view) {
                    float elevation = ViewCompat.getElevation(childAt);
                    if (elevation > f4) {
                        f4 = elevation;
                    }
                }
            }
            ViewCompat.setElevation(view, f4 + 1.0f);
            view.setTag(kg1.item_touch_helper_previous_elevation, fValueOf);
        }
        view.setTranslationX(f2);
        view.setTranslationY(f3);
    }

    @Override // com.bumptech.glide.manager.Lifecycle
    public void e(LifecycleListener lifecycleListener) {
    }

    @Override // androidx.recyclerview.widget.ItemTouchUIUtil
    public void onSelected(View view) {
    }

    @Override // androidx.recyclerview.widget.ItemTouchUIUtil
    public void onDrawOver(Canvas canvas, RecyclerView recyclerView, View view, float f2, float f3, int i2, boolean z2) {
    }
}

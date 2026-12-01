package defpackage;

import android.content.ClipData;
import android.content.ClipDescription;
import android.content.Context;
import android.graphics.Rect;
import android.media.browse.MediaBrowser;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.Parcel;
import android.os.SystemClock;
import android.service.media.MediaBrowserService;
import android.util.Log;
import android.view.ContentInfo;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;
import androidx.activity.result.ActivityResultRegistry;
import androidx.appcompat.app.e;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.appcompat.view.menu.b;
import androidx.appcompat.widget.ActionBarContextView;
import androidx.arch.core.util.Function;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.content.ContextCompat;
import androidx.core.view.ContentInfoCompat;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;
import com.bumptech.glide.util.Util;
import com.google.android.datatransport.cct.internal.BatchedLogRequest;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.internal.OnConnectionFailedListener;
import com.google.android.material.appbar.AppBarLayout;
import com.google.android.material.appbar.CollapsingToolbarLayout;
import com.google.crypto.tink.shaded.protobuf.Internal;
import com.google.firebase.encoders.DataEncoder;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStream;
import java.lang.reflect.Method;
import java.nio.charset.Charset;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class gv0 implements OnApplyWindowInsetsListener, fa, le, tz0, gx0, ks, ms, zw, Function, DataEncoder, mw0 {
    public static final sf0 c = new sf0(1);
    public static final gy2 d = new gy2(11);
    public static final wx2 e = new wx2(19);
    public final /* synthetic */ byte a;
    public Object b;

    public gv0(byte b) {
        i01 i01Var;
        this.a = b;
        switch (b) {
            case 1:
                int i = e63.zza;
                qw2 qw2Var = new qw2(new gc3[]{jg0.e, d}, (byte) 11);
                Charset charset = eb3.a;
                this.b = qw2Var;
                break;
            case 2:
                int i2 = ej3.zza;
                qw2 qw2Var2 = new qw2(new nk3[]{bh0.C, e}, (byte) 14);
                Charset charset2 = zj3.a;
                this.b = qw2Var2;
                break;
            case 4:
                break;
            case 19:
                this.b = null;
                break;
            default:
                ee1 ee1Var = ee1.c;
                try {
                    i01Var = (i01) Class.forName("com.google.crypto.tink.shaded.protobuf.DescriptorMessageInfoFactory").getDeclaredMethod("getInstance", null).invoke(null, null);
                } catch (Exception unused) {
                    i01Var = c;
                }
                i01[] i01VarArr = {sf0.b, i01Var};
                fv0 fv0Var = new fv0();
                fv0Var.a = i01VarArr;
                Charset charset3 = Internal.a;
                this.b = fv0Var;
                break;
        }
    }

    @Override // defpackage.ks
    public void a(int i) {
        ((ContentInfo.Builder) this.b).setFlags(i);
    }

    @Override // androidx.arch.core.util.Function
    public Object apply(Object obj) {
        return (ActivityResultRegistry) this.b;
    }

    @Override // defpackage.ms
    public Uri b() {
        return ((ContentInfo) this.b).getLinkUri();
    }

    @Override // defpackage.ks
    public ContentInfoCompat build() {
        return new ContentInfoCompat(new gv0(((ContentInfo.Builder) this.b).build()));
    }

    @Override // defpackage.le
    public void c(ConnectionResult connectionResult) {
        boolean zIsSuccess = connectionResult.isSuccess();
        ne neVar = (ne) this.b;
        if (zIsSuccess) {
            neVar.getRemoteService(null, ((vg0) neVar).B);
            return;
        }
        k11 k11Var = neVar.s;
        if (k11Var != null) {
            ((OnConnectionFailedListener) k11Var.b).onConnectionFailed(connectionResult);
        }
    }

    @Override // defpackage.ms
    public ClipData d() {
        return ((ContentInfo) this.b).getClip();
    }

    @Override // defpackage.tz0
    public void e(MenuBuilder menuBuilder, MenuItemImpl menuItemImpl) {
        b bVar = (b) this.b;
        Handler handler = bVar.f;
        handler.removeCallbacksAndMessages(null);
        ArrayList arrayList = bVar.h;
        int size = arrayList.size();
        int i = 0;
        while (true) {
            if (i >= size) {
                i = -1;
                break;
            } else if (menuBuilder == ((ok) arrayList.get(i)).menu) {
                break;
            } else {
                i++;
            }
        }
        if (i == -1) {
            return;
        }
        int i2 = i + 1;
        handler.postAtTime(new nk(this, i2 < arrayList.size() ? (ok) arrayList.get(i2) : null, menuItemImpl, menuBuilder, (byte) 0), menuBuilder, SystemClock.uptimeMillis() + 200);
    }

    @Override // defpackage.zw
    public int f() {
        return l() | (l() << 8);
    }

    @Override // com.google.firebase.encoders.DataEncoder
    public void g(BatchedLogRequest batchedLogRequest, BufferedWriter bufferedWriter) throws IOException {
        xn0 xn0Var = (xn0) this.b;
        jo0 jo0Var = new jo0(bufferedWriter, xn0Var.a, xn0Var.b, xn0Var.c, xn0Var.d);
        jo0Var.e(batchedLogRequest);
        jo0Var.g();
        jo0Var.b.flush();
    }

    @Override // defpackage.ms
    public Bundle getExtras() {
        return ((ContentInfo) this.b).getExtras();
    }

    @Override // defpackage.ms
    public int getFlags() {
        return ((ContentInfo) this.b).getFlags();
    }

    @Override // defpackage.ks
    public void h(Uri uri) {
        ((ContentInfo.Builder) this.b).setLinkUri(uri);
    }

    @Override // defpackage.tz0
    public void i(MenuBuilder menuBuilder, MenuItem menuItem) {
        ((b) this.b).f.removeCallbacksAndMessages(menuBuilder);
    }

    @Override // defpackage.ks
    public void j(ClipData clipData) {
        ((ContentInfo.Builder) this.b).setClip(clipData);
    }

    @Override // defpackage.zw
    public short l() throws IOException {
        int i = ((InputStream) this.b).read();
        if (i != -1) {
            return (short) i;
        }
        throw new yw();
    }

    @Override // defpackage.zw
    public int m(int i, byte[] bArr) throws yw {
        int i2 = 0;
        int i3 = 0;
        while (i2 < i && (i3 = ((InputStream) this.b).read(bArr, i2, i - i2)) != -1) {
            i2 += i3;
        }
        if (i2 == 0 && i3 == -1) {
            throw new yw();
        }
        return i2;
    }

    @Override // defpackage.ms
    public ContentInfo n() {
        return (ContentInfo) this.b;
    }

    /* JADX WARN: Unreachable blocks removed: 1, instructions: 1 */
    @Override // androidx.core.view.OnApplyWindowInsetsListener
    public WindowInsetsCompat onApplyWindowInsets(View view, WindowInsetsCompat windowInsetsCompat) {
        WindowInsetsCompat windowInsetsCompat2;
        int i;
        int i2;
        int i3;
        int i4;
        int i5 = 1;
        switch (this.a) {
            case 5:
                boolean z = false;
                AppBarLayout appBarLayout = (AppBarLayout) this.b;
                windowInsetsCompat2 = ViewCompat.getFitsSystemWindows(appBarLayout) ? windowInsetsCompat : null;
                if (!Objects.equals(appBarLayout.g, windowInsetsCompat2)) {
                    appBarLayout.g = windowInsetsCompat2;
                    if (appBarLayout.v != null && appBarLayout.getTopInset() > 0) {
                        z = true;
                    }
                    appBarLayout.setWillNotDraw(!z);
                    appBarLayout.requestLayout();
                }
                return windowInsetsCompat;
            case 6:
                int systemWindowInsetTop = windowInsetsCompat.getSystemWindowInsetTop();
                e eVar = (e) this.b;
                Context context = eVar.k;
                int systemWindowInsetTop2 = windowInsetsCompat.getSystemWindowInsetTop();
                ActionBarContextView actionBarContextView = eVar.v;
                if (actionBarContextView == null || !(actionBarContextView.getLayoutParams() instanceof ViewGroup.MarginLayoutParams)) {
                    i = 0;
                    i2 = 0;
                } else {
                    ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) eVar.v.getLayoutParams();
                    if (eVar.v.isShown()) {
                        if (eVar.d0 == null) {
                            eVar.d0 = new Rect();
                            eVar.e0 = new Rect();
                        }
                        Rect rect = eVar.d0;
                        Rect rect2 = eVar.e0;
                        rect.set(windowInsetsCompat.getSystemWindowInsetLeft(), windowInsetsCompat.getSystemWindowInsetTop(), windowInsetsCompat.getSystemWindowInsetRight(), windowInsetsCompat.getSystemWindowInsetBottom());
                        ViewGroup viewGroup = eVar.B;
                        if (Build.VERSION.SDK_INT >= 29) {
                            boolean z2 = wd2.a;
                            rd2.a(viewGroup, rect, rect2);
                            i3 = 0;
                        } else {
                            if (wd2.a) {
                                i3 = 0;
                            } else {
                                wd2.a = true;
                                i3 = 0;
                                try {
                                    Method declaredMethod = View.class.getDeclaredMethod("computeFitSystemWindows", Rect.class, Rect.class);
                                    wd2.b = declaredMethod;
                                    if (!declaredMethod.isAccessible()) {
                                        wd2.b.setAccessible(true);
                                    }
                                } catch (NoSuchMethodException unused) {
                                    Log.d("ViewUtils", "Could not find method computeFitSystemWindows. Oh well.");
                                }
                            }
                            Method method = wd2.b;
                            if (method != null) {
                                try {
                                    Object[] objArr = new Object[2];
                                    objArr[i3] = rect;
                                    objArr[1] = rect2;
                                    method.invoke(viewGroup, objArr);
                                } catch (Exception e2) {
                                    Log.d("ViewUtils", "Could not invoke computeFitSystemWindows", e2);
                                }
                            }
                        }
                        int i6 = rect.top;
                        int i7 = rect.left;
                        int i8 = rect.right;
                        WindowInsetsCompat rootWindowInsets = ViewCompat.getRootWindowInsets(eVar.B);
                        int systemWindowInsetLeft = rootWindowInsets == null ? i3 : rootWindowInsets.getSystemWindowInsetLeft();
                        int systemWindowInsetRight = rootWindowInsets == null ? i3 : rootWindowInsets.getSystemWindowInsetRight();
                        if (marginLayoutParams.topMargin == i6 && marginLayoutParams.leftMargin == i7 && marginLayoutParams.rightMargin == i8) {
                            i4 = i3;
                        } else {
                            marginLayoutParams.topMargin = i6;
                            marginLayoutParams.leftMargin = i7;
                            marginLayoutParams.rightMargin = i8;
                            i4 = 1;
                        }
                        if (i6 <= 0 || eVar.D != null) {
                            View view2 = eVar.D;
                            if (view2 != null) {
                                ViewGroup.MarginLayoutParams marginLayoutParams2 = (ViewGroup.MarginLayoutParams) view2.getLayoutParams();
                                int i9 = marginLayoutParams2.height;
                                int i10 = marginLayoutParams.topMargin;
                                if (i9 != i10 || marginLayoutParams2.leftMargin != systemWindowInsetLeft || marginLayoutParams2.rightMargin != systemWindowInsetRight) {
                                    marginLayoutParams2.height = i10;
                                    marginLayoutParams2.leftMargin = systemWindowInsetLeft;
                                    marginLayoutParams2.rightMargin = systemWindowInsetRight;
                                    eVar.D.setLayoutParams(marginLayoutParams2);
                                }
                            }
                        } else {
                            View view3 = new View(context);
                            eVar.D = view3;
                            view3.setVisibility(8);
                            FrameLayout.LayoutParams layoutParams = new FrameLayout.LayoutParams(-1, marginLayoutParams.topMargin, 51);
                            layoutParams.leftMargin = systemWindowInsetLeft;
                            layoutParams.rightMargin = systemWindowInsetRight;
                            eVar.B.addView(eVar.D, -1, layoutParams);
                        }
                        View view4 = eVar.D;
                        i5 = view4 == null ? i3 : 1;
                        if (i5 != 0 && view4.getVisibility() != 0) {
                            View view5 = eVar.D;
                            view5.setBackgroundColor((ViewCompat.getWindowSystemUiVisibility(view5) & 8192) != 0 ? ContextCompat.getColor(context, vf1.abc_decor_view_status_guard_light) : ContextCompat.getColor(context, vf1.abc_decor_view_status_guard));
                        }
                        if (!eVar.I && i5 != 0) {
                            systemWindowInsetTop2 = i3;
                        }
                        i2 = i5;
                        i5 = i4;
                        i = i3;
                        break;
                    } else {
                        i = 0;
                        if (marginLayoutParams.topMargin != 0) {
                            marginLayoutParams.topMargin = 0;
                            i2 = 0;
                        } else {
                            i2 = 0;
                            i5 = 0;
                        }
                    }
                    if (i5 != 0) {
                        eVar.v.setLayoutParams(marginLayoutParams);
                    }
                }
                View view6 = eVar.D;
                if (view6 != null) {
                    if (i2 == 0) {
                        i = 8;
                    }
                    view6.setVisibility(i);
                }
                return ViewCompat.onApplyWindowInsets(view, systemWindowInsetTop != systemWindowInsetTop2 ? windowInsetsCompat.replaceSystemWindowInsets(windowInsetsCompat.getSystemWindowInsetLeft(), systemWindowInsetTop2, windowInsetsCompat.getSystemWindowInsetRight(), windowInsetsCompat.getSystemWindowInsetBottom()) : windowInsetsCompat);
            case 12:
                CollapsingToolbarLayout collapsingToolbarLayout = (CollapsingToolbarLayout) this.b;
                windowInsetsCompat2 = ViewCompat.getFitsSystemWindows(collapsingToolbarLayout) ? windowInsetsCompat : null;
                if (!Objects.equals(collapsingToolbarLayout.A, windowInsetsCompat2)) {
                    collapsingToolbarLayout.A = windowInsetsCompat2;
                    collapsingToolbarLayout.requestLayout();
                }
                return windowInsetsCompat.consumeSystemWindowInsets();
            default:
                return ((CoordinatorLayout) this.b).setWindowInsets(windowInsetsCompat);
        }
    }

    @Override // defpackage.ms
    public int p() {
        return ((ContentInfo) this.b).getSource();
    }

    public void r(Object obj) {
        MediaBrowserService.Result result = (MediaBrowserService.Result) this.b;
        if (!(obj instanceof List)) {
            if (!(obj instanceof Parcel)) {
                result.sendResult(null);
                return;
            }
            Parcel parcel = (Parcel) obj;
            parcel.setDataPosition(0);
            result.sendResult(MediaBrowser.MediaItem.CREATOR.createFromParcel(parcel));
            parcel.recycle();
            return;
        }
        List<Parcel> list = (List) obj;
        ArrayList arrayList = new ArrayList(list.size());
        for (Parcel parcel2 : list) {
            parcel2.setDataPosition(0);
            arrayList.add((MediaBrowser.MediaItem) MediaBrowser.MediaItem.CREATOR.createFromParcel(parcel2));
            parcel2.recycle();
        }
        result.sendResult(arrayList);
    }

    @Override // defpackage.ks
    public void setExtras(Bundle bundle) {
        ((ContentInfo.Builder) this.b).setExtras(bundle);
    }

    @Override // defpackage.zw
    public long skip(long j) throws IOException {
        InputStream inputStream = (InputStream) this.b;
        if (j < 0) {
            return 0L;
        }
        long j2 = j;
        while (j2 > 0) {
            long jSkip = inputStream.skip(j2);
            if (jSkip <= 0) {
                if (inputStream.read() == -1) {
                    break;
                }
                jSkip = 1;
            }
            j2 -= jSkip;
        }
        return j - j2;
    }

    public String toString() {
        switch (this.a) {
            case 14:
                return "ContentInfoCompat{" + ((ContentInfo) this.b) + "}";
            default:
                return super.toString();
        }
    }

    public void k(int i) {
    }

    public void o(int i) {
    }

    @Override // defpackage.fa
    public void q(int i, float f) {
    }

    public gv0(ne neVar) {
        this.a = (byte) 9;
        Objects.requireNonNull(neVar);
        this.b = neVar;
    }

    public /* synthetic */ gv0(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    public gv0(Uri uri, ClipDescription clipDescription, Uri uri2) {
        this.a = (byte) 20;
        if (Build.VERSION.SDK_INT >= 25) {
            this.b = new fl0(uri, clipDescription, uri2);
        } else {
            this.b = new ao(uri, clipDescription, uri2, (byte) 5);
        }
    }

    public gv0(int i) {
        this.a = (byte) 25;
        this.b = Util.createQueue(i);
        for (int i2 = 0; i2 < i; i2++) {
            ((Queue) this.b).offer(new ct0());
        }
    }

    public gv0(ContentInfo contentInfo) {
        this.a = (byte) 14;
        contentInfo.getClass();
        this.b = f3.l(contentInfo);
    }

    public gv0(ClipData clipData, int i) {
        this.a = (byte) 13;
        this.b = f3.i(clipData, i);
    }

    public gv0(ContentInfoCompat contentInfoCompat) {
        this.a = (byte) 13;
        f3.s();
        this.b = f3.j(contentInfoCompat.toContentInfo());
    }
}

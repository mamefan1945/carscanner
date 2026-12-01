package androidx.core.app;

import android.app.Notification;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.drawable.Icon;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.a81;
import defpackage.d72;
import defpackage.vd;
import defpackage.x71;
import defpackage.y71;
import defpackage.z71;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x extends NotificationCompat.Style {
    public boolean g;
    public IconCompat i;
    public IconCompat j;
    public IconCompat k;
    public ArrayList d = new ArrayList();
    public ArrayList e = new ArrayList();
    public int f = 0;
    public boolean h = true;

    public static IconCompat c(Parcelable parcelable) {
        if (parcelable == null) {
            return null;
        }
        if (parcelable instanceof Icon) {
            return IconCompat.createFromIcon((Icon) parcelable);
        }
        if (parcelable instanceof Bitmap) {
            return IconCompat.createWithBitmap((Bitmap) parcelable);
        }
        return null;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void addCompatExtras(Bundle bundle) {
        super.addCompatExtras(bundle);
        if (Build.VERSION.SDK_INT <= 36) {
            ArrayList arrayList = this.d;
            ArrayList<? extends Parcelable> arrayList2 = new ArrayList<>();
            if (arrayList != null && !arrayList.isEmpty()) {
                for (int i = 0; i < arrayList.size(); i++) {
                    a81 a81Var = (a81) arrayList.get(i);
                    if (a81Var.a > 0) {
                        Bundle bundle2 = new Bundle();
                        bundle2.putInt("length", a81Var.a);
                        bundle2.putInt("id", a81Var.b);
                        bundle2.putInt("colorInt", a81Var.c);
                        bundle2.putInt("semanticStyle", a81Var.d);
                        arrayList2.add(bundle2);
                    }
                }
            }
            bundle.putParcelableArrayList(NotificationCompat.EXTRA_PROGRESS_SEGMENTS, arrayList2);
            ArrayList arrayList3 = this.e;
            ArrayList<? extends Parcelable> arrayList4 = new ArrayList<>();
            if (arrayList3 != null && !arrayList3.isEmpty()) {
                for (int i2 = 0; i2 < arrayList3.size(); i2++) {
                    z71 z71Var = (z71) arrayList3.get(i2);
                    if (z71Var.a >= 0) {
                        Bundle bundle3 = new Bundle();
                        bundle3.putInt("position", z71Var.a);
                        bundle3.putInt("id", z71Var.b);
                        bundle3.putInt("colorInt", z71Var.c);
                        bundle3.putInt("semanticStyle", z71Var.d);
                        arrayList4.add(bundle3);
                    }
                }
            }
            bundle.putParcelableArrayList(NotificationCompat.EXTRA_PROGRESS_POINTS, arrayList4);
        }
        if (Build.VERSION.SDK_INT < 36) {
            bundle.putInt(NotificationCompat.EXTRA_PROGRESS, this.f);
            bundle.putBoolean(NotificationCompat.EXTRA_PROGRESS_INDETERMINATE, this.g);
            bundle.putInt(NotificationCompat.EXTRA_PROGRESS_MAX, d());
            bundle.putBoolean(NotificationCompat.EXTRA_STYLED_BY_PROGRESS, this.h);
            NotificationCompat.Builder builder = this.mBuilder;
            Context context = builder != null ? builder.mContext : null;
            if (context == null) {
                return;
            }
            IconCompat iconCompat = this.i;
            if (iconCompat != null) {
                bundle.putParcelable(NotificationCompat.EXTRA_PROGRESS_TRACKER_ICON, iconCompat.toIcon(context));
            } else {
                bundle.remove(NotificationCompat.EXTRA_PROGRESS_TRACKER_ICON);
            }
            IconCompat iconCompat2 = this.j;
            if (iconCompat2 != null) {
                bundle.putParcelable(NotificationCompat.EXTRA_PROGRESS_START_ICON, iconCompat2.toIcon(context));
            } else {
                bundle.remove(NotificationCompat.EXTRA_PROGRESS_START_ICON);
            }
            IconCompat iconCompat3 = this.k;
            if (iconCompat3 != null) {
                bundle.putParcelable(NotificationCompat.EXTRA_PROGRESS_END_ICON, iconCompat3.toIcon(context));
            } else {
                bundle.remove(NotificationCompat.EXTRA_PROGRESS_END_ICON);
            }
        }
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        Notification.Builder builder = notificationBuilderWithBuilderAccessor.getBuilder();
        int i = Build.VERSION.SDK_INT;
        if (i < 36) {
            int iD = d();
            builder.setProgress(iD, Math.min(this.f, iD), this.g);
            return;
        }
        Context context = notificationBuilderWithBuilderAccessor instanceof z ? ((z) notificationBuilderWithBuilderAccessor).a : null;
        Notification.ProgressStyle progressStyleC = vd.c();
        x71.h(progressStyleC, this.h);
        x71.a(progressStyleC, this.f);
        x71.c(progressStyleC, this.g);
        IconCompat iconCompat = this.j;
        x71.f(progressStyleC, iconCompat != null ? iconCompat.toIcon(context) : null);
        IconCompat iconCompat2 = this.k;
        x71.b(progressStyleC, iconCompat2 != null ? iconCompat2.toIcon(context) : null);
        IconCompat iconCompat3 = this.i;
        x71.g(progressStyleC, iconCompat3 != null ? iconCompat3.toIcon(context) : null);
        ArrayList arrayList = this.e;
        if (i >= 37) {
            y71.a(progressStyleC, arrayList);
            y71.b(progressStyleC, this.d);
        } else {
            x71.d(progressStyleC, arrayList);
            x71.e(progressStyleC, this.d);
        }
        builder.setStyle(progressStyleC);
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void clearCompatExtraKeys(Bundle bundle) {
        super.clearCompatExtraKeys(bundle);
        bundle.remove(NotificationCompat.EXTRA_PROGRESS_SEGMENTS);
        bundle.remove(NotificationCompat.EXTRA_PROGRESS);
        bundle.remove(NotificationCompat.EXTRA_STYLED_BY_PROGRESS);
        bundle.remove(NotificationCompat.EXTRA_PROGRESS_TRACKER_ICON);
        bundle.remove(NotificationCompat.EXTRA_PROGRESS_START_ICON);
        bundle.remove(NotificationCompat.EXTRA_PROGRESS_END_ICON);
        bundle.remove(NotificationCompat.EXTRA_PROGRESS_POINTS);
        bundle.remove(NotificationCompat.EXTRA_PROGRESS_INDETERMINATE);
    }

    public final int d() {
        ArrayList arrayList = this.d;
        if (arrayList == null || arrayList.isEmpty()) {
            return 100;
        }
        int i = 0;
        int i2 = 0;
        for (int i3 = 0; i3 < arrayList.size(); i3++) {
            int i4 = ((a81) arrayList.get(i3)).a;
            if (i4 > 0) {
                long j = ((long) i2) + ((long) i4);
                i2 = (int) j;
                if (j != i2) {
                    try {
                        throw new ArithmeticException();
                    } catch (ArithmeticException unused) {
                        return 100;
                    }
                }
                i++;
            }
        }
        if (i == 0) {
            return 100;
        }
        return i2;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final boolean displayCustomViewInline() {
        return true;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final String getClassName() {
        return "androidx.core.app.NotificationCompat$ProgressStyle";
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void restoreFromCompatExtras(Bundle bundle) {
        super.restoreFromCompatExtras(bundle);
        ArrayList arrayListM = d72.m(Bundle.class, bundle, NotificationCompat.EXTRA_PROGRESS_SEGMENTS);
        ArrayList arrayList = new ArrayList();
        if (arrayListM != null && !arrayListM.isEmpty()) {
            for (int i = 0; i < arrayListM.size(); i++) {
                Bundle bundle2 = (Bundle) arrayListM.get(i);
                int i2 = bundle2.getInt("length");
                if (i2 > 0) {
                    int i3 = bundle2.getInt("id");
                    int i4 = bundle2.getInt("colorInt", 0);
                    int i5 = bundle2.getInt("semanticStyle", 0);
                    a81 a81Var = new a81();
                    a81Var.a = i2;
                    a81Var.b = i3;
                    a81Var.c = i4;
                    a81Var.d = i5;
                    arrayList.add(a81Var);
                }
            }
        }
        this.d = arrayList;
        this.f = bundle.getInt(NotificationCompat.EXTRA_PROGRESS, 0);
        this.g = bundle.getBoolean(NotificationCompat.EXTRA_PROGRESS_INDETERMINATE, false);
        this.h = bundle.getBoolean(NotificationCompat.EXTRA_STYLED_BY_PROGRESS, true);
        ArrayList arrayListM2 = d72.m(Bundle.class, bundle, NotificationCompat.EXTRA_PROGRESS_POINTS);
        ArrayList arrayList2 = new ArrayList();
        if (arrayListM2 != null && !arrayListM2.isEmpty()) {
            for (int i6 = 0; i6 < arrayListM2.size(); i6++) {
                Bundle bundle3 = (Bundle) arrayListM2.get(i6);
                int i7 = bundle3.getInt("position");
                if (i7 >= 0) {
                    int i8 = bundle3.getInt("id");
                    int i9 = bundle3.getInt("colorInt", 0);
                    int i10 = bundle3.getInt("semanticStyle", 0);
                    z71 z71Var = new z71();
                    z71Var.a = i7;
                    z71Var.b = i8;
                    z71Var.c = i9;
                    z71Var.d = i10;
                    arrayList2.add(z71Var);
                }
            }
        }
        this.e = arrayList2;
        this.i = c((Parcelable) d72.l(Icon.class, bundle, NotificationCompat.EXTRA_PROGRESS_TRACKER_ICON));
        this.j = c((Parcelable) d72.l(Icon.class, bundle, NotificationCompat.EXTRA_PROGRESS_START_ICON));
        this.k = c((Parcelable) d72.l(Icon.class, bundle, NotificationCompat.EXTRA_PROGRESS_END_ICON));
    }
}

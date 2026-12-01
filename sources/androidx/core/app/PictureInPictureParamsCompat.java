package androidx.core.app;

import android.app.PictureInPictureParams;
import android.app.RemoteAction;
import android.graphics.Rect;
import android.os.Build;
import android.util.Rational;
import defpackage.qw;
import defpackage.va1;
import defpackage.wa1;
import defpackage.xa1;
import defpackage.y40;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PictureInPictureParamsCompat {
    public final boolean a;
    public final Rational b;
    public final List c;
    public final Rect d;
    public final boolean e;
    public final RemoteAction f;
    public final Rational g;
    public final CharSequence h;
    public final CharSequence i;

    public PictureInPictureParamsCompat(boolean z, Rational rational, List list, Rect rect, boolean z2, RemoteAction remoteAction, Rational rational2, CharSequence charSequence, CharSequence charSequence2, int i, qw qwVar) {
        this((i & 1) != 0 ? true : z, (i & 2) != 0 ? null : rational, (i & 4) != 0 ? y40.INSTANCE : list, (i & 8) != 0 ? null : rect, (i & 16) != 0 ? false : z2, (i & 32) != 0 ? null : remoteAction, (i & 64) != 0 ? null : rational2, (i & 128) != 0 ? null : charSequence, (i & 256) != 0 ? null : charSequence2);
    }

    public final List<RemoteAction> getActions() {
        return this.c;
    }

    public final Rational getAspectRatio() {
        return this.b;
    }

    public final RemoteAction getCloseAction() {
        return this.f;
    }

    public final Rational getExpandedAspectRatio() {
        return this.g;
    }

    public final Rect getSourceRectHint() {
        return this.d;
    }

    public final CharSequence getSubTitle() {
        return this.i;
    }

    public final CharSequence getTitle() {
        return this.h;
    }

    public final boolean isEnabled() {
        return this.a;
    }

    public final boolean isSeamlessResizeEnabled() {
        return this.e;
    }

    public final PictureInPictureParams toPictureInPictureParams() {
        int i = Build.VERSION.SDK_INT;
        Rect rect = this.d;
        List list = this.c;
        Rational rational = this.b;
        if (i >= 33) {
            return xa1.a(this.a, rational, list, rect, this.e, this.f, this.g, this.h, this.i);
        }
        return i >= 31 ? wa1.a(rational, list, rect, this.a, this.e) : va1.a(rational, list, rect);
    }

    public PictureInPictureParamsCompat(boolean z, Rational rational, List<RemoteAction> list, Rect rect, boolean z2, RemoteAction remoteAction, Rational rational2, CharSequence charSequence, CharSequence charSequence2) {
        list.getClass();
        this.a = z;
        this.b = rational;
        this.c = list;
        this.d = rect;
        this.e = z2;
        this.f = remoteAction;
        this.g = rational2;
        this.h = charSequence;
        this.i = charSequence2;
    }

    public PictureInPictureParamsCompat() {
        this(false, null, null, null, false, null, null, null, null, 511, null);
    }
}

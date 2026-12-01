package androidx.core.view.contentcapture;

import android.os.Build;
import android.view.View;
import android.view.ViewStructure;
import android.view.autofill.AutofillId;
import android.view.contentcapture.ContentCaptureSession;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewStructureCompat;
import androidx.core.view.autofill.AutofillIdCompat;
import defpackage.q0;
import defpackage.ua;
import defpackage.y0;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ContentCaptureSessionCompat {
    public final Object a;
    public final View b;

    public ContentCaptureSessionCompat(ContentCaptureSession contentCaptureSession, View view) {
        this.a = contentCaptureSession;
        this.b = view;
    }

    public static ContentCaptureSessionCompat toContentCaptureSessionCompat(ContentCaptureSession contentCaptureSession, View view) {
        return new ContentCaptureSessionCompat(contentCaptureSession, view);
    }

    public AutofillId newAutofillId(long j) {
        if (Build.VERSION.SDK_INT < 29) {
            return null;
        }
        ContentCaptureSession contentCaptureSessionN = q0.n(this.a);
        AutofillIdCompat autofillId = ViewCompat.getAutofillId(this.b);
        Objects.requireNonNull(autofillId);
        return ua.p(contentCaptureSessionN, autofillId.toAutofillId(), j);
    }

    public ViewStructureCompat newVirtualViewStructure(AutofillId autofillId, long j) {
        if (Build.VERSION.SDK_INT >= 29) {
            return ViewStructureCompat.toViewStructureCompat(ua.r(q0.n(this.a), autofillId, j));
        }
        return null;
    }

    public void notifyViewTextChanged(AutofillId autofillId, CharSequence charSequence) {
        if (Build.VERSION.SDK_INT >= 29) {
            ua.t(q0.n(this.a), autofillId, charSequence);
        }
    }

    public void notifyViewsAppeared(List<ViewStructure> list) {
        int i = Build.VERSION.SDK_INT;
        Object obj = this.a;
        if (i >= 34) {
            y0.l(q0.n(obj), list);
            return;
        }
        if (i >= 29) {
            ContentCaptureSession contentCaptureSessionN = q0.n(obj);
            View view = this.b;
            ViewStructure viewStructureQ = ua.q(contentCaptureSessionN, view);
            viewStructureQ.getExtras().putBoolean("TREAT_AS_VIEW_TREE_APPEARING", true);
            ua.s(q0.n(obj), viewStructureQ);
            for (int i2 = 0; i2 < list.size(); i2++) {
                ua.s(q0.n(obj), list.get(i2));
            }
            ViewStructure viewStructureQ2 = ua.q(q0.n(obj), view);
            viewStructureQ2.getExtras().putBoolean("TREAT_AS_VIEW_TREE_APPEARED", true);
            ua.s(q0.n(obj), viewStructureQ2);
        }
    }

    public void notifyViewsDisappeared(long[] jArr) {
        int i = Build.VERSION.SDK_INT;
        View view = this.b;
        Object obj = this.a;
        if (i >= 34) {
            ContentCaptureSession contentCaptureSessionN = q0.n(obj);
            AutofillIdCompat autofillId = ViewCompat.getAutofillId(view);
            Objects.requireNonNull(autofillId);
            ua.u(contentCaptureSessionN, autofillId.toAutofillId(), jArr);
            return;
        }
        if (i >= 29) {
            ViewStructure viewStructureQ = ua.q(q0.n(obj), view);
            viewStructureQ.getExtras().putBoolean("TREAT_AS_VIEW_TREE_APPEARING", true);
            ua.s(q0.n(obj), viewStructureQ);
            ContentCaptureSession contentCaptureSessionN2 = q0.n(obj);
            AutofillIdCompat autofillId2 = ViewCompat.getAutofillId(view);
            Objects.requireNonNull(autofillId2);
            ua.u(contentCaptureSessionN2, autofillId2.toAutofillId(), jArr);
            ViewStructure viewStructureQ2 = ua.q(q0.n(obj), view);
            viewStructureQ2.getExtras().putBoolean("TREAT_AS_VIEW_TREE_APPEARED", true);
            ua.s(q0.n(obj), viewStructureQ2);
        }
    }

    public ContentCaptureSession toContentCaptureSession() {
        return q0.n(this.a);
    }
}

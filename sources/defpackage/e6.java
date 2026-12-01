package defpackage;

import android.content.Context;
import android.content.DialogInterface;
import android.content.res.TypedArray;
import android.graphics.drawable.Drawable;
import android.os.Message;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.view.ViewStub;
import android.view.Window;
import android.widget.Button;
import android.widget.ImageView;
import android.widget.ListAdapter;
import android.widget.TextView;
import androidx.appcompat.app.AlertController$RecycleListView;
import androidx.appcompat.app.AlertDialog;
import androidx.core.widget.NestedScrollView;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e6 {
    public NestedScrollView A;
    public Drawable C;
    public ImageView D;
    public TextView E;
    public TextView F;
    public View G;
    public ListAdapter H;
    public final int J;
    public final int K;
    public final int L;
    public final int M;
    public final int N;
    public final boolean O;
    public final c6 P;
    public final Context a;
    public final AlertDialog b;
    public final Window c;
    public final int d;
    public CharSequence e;
    public CharSequence f;
    public AlertController$RecycleListView g;
    public View h;
    public int i;
    public int j;
    public int k;
    public int l;
    public int m;
    public Button o;
    public CharSequence p;
    public Message q;
    public Drawable r;
    public Button s;
    public CharSequence t;
    public Message u;
    public Drawable v;
    public Button w;
    public CharSequence x;
    public Message y;
    public Drawable z;
    public boolean n = false;
    public int B = 0;
    public int I = -1;
    public final i1 Q = new i1(this, 2);

    public e6(Context context, AlertDialog alertDialog, Window window) {
        this.a = context;
        this.b = alertDialog;
        this.c = window;
        c6 c6Var = new c6();
        c6Var.a = new WeakReference(alertDialog);
        this.P = c6Var;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(null, ni1.AlertDialog, of1.alertDialogStyle, 0);
        this.J = typedArrayObtainStyledAttributes.getResourceId(ni1.AlertDialog_android_layout, 0);
        typedArrayObtainStyledAttributes.getResourceId(ni1.AlertDialog_buttonPanelSideLayout, 0);
        this.K = typedArrayObtainStyledAttributes.getResourceId(ni1.AlertDialog_listLayout, 0);
        this.L = typedArrayObtainStyledAttributes.getResourceId(ni1.AlertDialog_multiChoiceItemLayout, 0);
        this.M = typedArrayObtainStyledAttributes.getResourceId(ni1.AlertDialog_singleChoiceItemLayout, 0);
        this.N = typedArrayObtainStyledAttributes.getResourceId(ni1.AlertDialog_listItemLayout, 0);
        this.O = typedArrayObtainStyledAttributes.getBoolean(ni1.AlertDialog_showTitle, true);
        this.d = typedArrayObtainStyledAttributes.getDimensionPixelSize(ni1.AlertDialog_buttonIconDimen, 0);
        typedArrayObtainStyledAttributes.recycle();
        alertDialog.supportRequestWindowFeature(1);
    }

    public static boolean a(View view) {
        if (view.onCheckIsTextEditor()) {
            return true;
        }
        if (!(view instanceof ViewGroup)) {
            return false;
        }
        ViewGroup viewGroup = (ViewGroup) view;
        int childCount = viewGroup.getChildCount();
        while (childCount > 0) {
            childCount--;
            if (a(viewGroup.getChildAt(childCount))) {
                return true;
            }
        }
        return false;
    }

    public static ViewGroup b(View view, View view2) {
        if (view == null) {
            if (view2 instanceof ViewStub) {
                view2 = ((ViewStub) view2).inflate();
            }
            return (ViewGroup) view2;
        }
        if (view2 != null) {
            ViewParent parent = view2.getParent();
            if (parent instanceof ViewGroup) {
                ((ViewGroup) parent).removeView(view2);
            }
        }
        if (view instanceof ViewStub) {
            view = ((ViewStub) view).inflate();
        }
        return (ViewGroup) view;
    }

    public final void c(int i, CharSequence charSequence, DialogInterface.OnClickListener onClickListener, Message message, Drawable drawable) {
        if (message == null && onClickListener != null) {
            message = this.P.obtainMessage(i, onClickListener);
        }
        if (i == -3) {
            this.x = charSequence;
            this.y = message;
            this.z = drawable;
        } else if (i == -2) {
            this.t = charSequence;
            this.u = message;
            this.v = drawable;
        } else {
            if (i != -1) {
                jj1.h("Button does not exist");
                return;
            }
            this.p = charSequence;
            this.q = message;
            this.r = drawable;
        }
    }

    public final void d(int i) {
        this.C = null;
        this.B = i;
        ImageView imageView = this.D;
        if (imageView != null) {
            if (i == 0) {
                imageView.setVisibility(8);
            } else {
                imageView.setVisibility(0);
                this.D.setImageResource(this.B);
            }
        }
    }
}

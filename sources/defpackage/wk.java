package defpackage;

import android.graphics.Matrix;
import android.graphics.PointF;
import android.graphics.Rect;
import android.util.Property;
import android.view.View;
import android.widget.ImageView;
import androidx.core.view.ViewCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wk extends Property {
    public final /* synthetic */ byte a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ wk(Class cls, String str, byte b) {
        super(cls, str);
        this.a = b;
    }

    @Override // android.util.Property
    public final Object get(Object obj) {
        switch (this.a) {
            case 0:
                return null;
            case 1:
                return null;
            case 2:
                return null;
            case 3:
                return null;
            case 4:
                return null;
            case 5:
                return null;
            case 6:
                return null;
            case 7:
                return null;
            case 8:
                return Float.valueOf(((um) obj).g);
            case 9:
                return Float.valueOf(((x00) obj).b());
            case 10:
                return Float.valueOf(((View) obj).getLayoutParams().width);
            case 11:
                return Float.valueOf(((View) obj).getLayoutParams().height);
            case 12:
                return Float.valueOf(ViewCompat.getPaddingStart((View) obj));
            case 13:
                return Float.valueOf(ViewCompat.getPaddingEnd((View) obj));
            case 14:
                return Float.valueOf(ud2.a.d((View) obj));
            default:
                return ((View) obj).getClipBounds();
        }
    }

    @Override // android.util.Property
    public final void set(Object obj, Object obj2) {
        switch (this.a) {
            case 0:
                yk ykVar = (yk) obj;
                PointF pointF = (PointF) obj2;
                ykVar.getClass();
                ykVar.a = Math.round(pointF.x);
                int iRound = Math.round(pointF.y);
                ykVar.b = iRound;
                int i = ykVar.f + 1;
                ykVar.f = i;
                if (i == ykVar.g) {
                    ud2.a(ykVar.e, ykVar.a, iRound, ykVar.c, ykVar.d);
                    ykVar.f = 0;
                    ykVar.g = 0;
                }
                break;
            case 1:
                yk ykVar2 = (yk) obj;
                PointF pointF2 = (PointF) obj2;
                ykVar2.getClass();
                ykVar2.c = Math.round(pointF2.x);
                int iRound2 = Math.round(pointF2.y);
                ykVar2.d = iRound2;
                int i2 = ykVar2.g + 1;
                ykVar2.g = i2;
                if (ykVar2.f == i2) {
                    ud2.a(ykVar2.e, ykVar2.a, ykVar2.b, ykVar2.c, iRound2);
                    ykVar2.f = 0;
                    ykVar2.g = 0;
                }
                break;
            case 2:
                View view = (View) obj;
                PointF pointF3 = (PointF) obj2;
                ud2.a(view, view.getLeft(), view.getTop(), Math.round(pointF3.x), Math.round(pointF3.y));
                break;
            case 3:
                View view2 = (View) obj;
                PointF pointF4 = (PointF) obj2;
                ud2.a(view2, Math.round(pointF4.x), Math.round(pointF4.y), view2.getRight(), view2.getBottom());
                break;
            case 4:
                View view3 = (View) obj;
                PointF pointF5 = (PointF) obj2;
                int iRound3 = Math.round(pointF5.x);
                int iRound4 = Math.round(pointF5.y);
                ud2.a(view3, iRound3, iRound4, view3.getWidth() + iRound3, view3.getHeight() + iRound4);
                break;
            case 5:
                ia3.b((ImageView) obj, (Matrix) obj2);
                break;
            case 6:
                bl blVar = (bl) obj;
                float[] fArr = (float[]) obj2;
                System.arraycopy(fArr, 0, blVar.c, 0, fArr.length);
                blVar.a();
                break;
            case 7:
                bl blVar2 = (bl) obj;
                PointF pointF6 = (PointF) obj2;
                blVar2.getClass();
                blVar2.d = pointF6.x;
                blVar2.e = pointF6.y;
                blVar2.a();
                break;
            case 8:
                ((um) obj).g = ((Float) obj2).floatValue();
                break;
            case 9:
                x00 x00Var = (x00) obj;
                float fFloatValue = ((Float) obj2).floatValue();
                if (x00Var.h != fFloatValue) {
                    x00Var.h = fFloatValue;
                    x00Var.invalidateSelf();
                }
                break;
            case 10:
                View view4 = (View) obj;
                view4.getLayoutParams().width = ((Float) obj2).intValue();
                view4.requestLayout();
                break;
            case 11:
                View view5 = (View) obj;
                view5.getLayoutParams().height = ((Float) obj2).intValue();
                view5.requestLayout();
                break;
            case 12:
                View view6 = (View) obj;
                ViewCompat.setPaddingRelative(view6, ((Float) obj2).intValue(), view6.getPaddingTop(), ViewCompat.getPaddingEnd(view6), view6.getPaddingBottom());
                break;
            case 13:
                View view7 = (View) obj;
                ViewCompat.setPaddingRelative(view7, ViewCompat.getPaddingStart(view7), view7.getPaddingTop(), ((Float) obj2).intValue(), view7.getPaddingBottom());
                break;
            case 14:
                ud2.b((View) obj, ((Float) obj2).floatValue());
                break;
            default:
                ((View) obj).setClipBounds((Rect) obj2);
                break;
        }
    }
}

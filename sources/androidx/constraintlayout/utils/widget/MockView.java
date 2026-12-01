package androidx.constraintlayout.utils.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.Rect;
import android.util.AttributeSet;
import android.view.View;
import defpackage.gi1;
import defpackage.p11;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MockView extends View {
    public final Paint a;
    public final Paint b;
    public final Paint c;
    public boolean d;
    public boolean e;
    public final Rect f;
    public int g;
    public int h;
    public int i;
    public int j;
    protected String mText;

    public MockView(Context context) {
        super(context);
        this.a = new Paint();
        this.b = new Paint();
        this.c = new Paint();
        this.d = true;
        this.e = true;
        this.mText = null;
        this.f = new Rect();
        this.g = Color.argb(p11.ACTION_MASK, 0, 0, 0);
        this.h = Color.argb(p11.ACTION_MASK, 200, 200, 200);
        this.i = Color.argb(p11.ACTION_MASK, 50, 50, 50);
        this.j = 4;
        a(context, null);
    }

    public final void a(Context context, AttributeSet attributeSet) {
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.MockView);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.MockView_mock_label) {
                    this.mText = typedArrayObtainStyledAttributes.getString(index);
                } else if (index == gi1.MockView_mock_showDiagonals) {
                    this.d = typedArrayObtainStyledAttributes.getBoolean(index, this.d);
                } else if (index == gi1.MockView_mock_diagonalsColor) {
                    this.g = typedArrayObtainStyledAttributes.getColor(index, this.g);
                } else if (index == gi1.MockView_mock_labelBackgroundColor) {
                    this.i = typedArrayObtainStyledAttributes.getColor(index, this.i);
                } else if (index == gi1.MockView_mock_labelColor) {
                    this.h = typedArrayObtainStyledAttributes.getColor(index, this.h);
                } else if (index == gi1.MockView_mock_showLabel) {
                    this.e = typedArrayObtainStyledAttributes.getBoolean(index, this.e);
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }
        if (this.mText == null) {
            try {
                this.mText = context.getResources().getResourceEntryName(getId());
            } catch (Exception unused) {
            }
        }
        int i2 = this.g;
        Paint paint = this.a;
        paint.setColor(i2);
        paint.setAntiAlias(true);
        int i3 = this.h;
        Paint paint2 = this.b;
        paint2.setColor(i3);
        paint2.setAntiAlias(true);
        this.c.setColor(this.i);
        this.j = Math.round((getResources().getDisplayMetrics().xdpi / 160.0f) * this.j);
    }

    @Override // android.view.View
    public void onDraw(Canvas canvas) {
        Canvas canvas2;
        super.onDraw(canvas);
        int width = getWidth();
        int height = getHeight();
        if (this.d) {
            width--;
            height--;
            float f = width;
            float f2 = height;
            canvas2 = canvas;
            canvas2.drawLine(qf.HUE_RED, qf.HUE_RED, f, f2, this.a);
            canvas2.drawLine(qf.HUE_RED, f2, f, qf.HUE_RED, this.a);
            canvas2.drawLine(qf.HUE_RED, qf.HUE_RED, f, qf.HUE_RED, this.a);
            canvas2.drawLine(f, qf.HUE_RED, f, f2, this.a);
            canvas2.drawLine(f, f2, qf.HUE_RED, f2, this.a);
            canvas2.drawLine(qf.HUE_RED, f2, qf.HUE_RED, qf.HUE_RED, this.a);
        } else {
            canvas2 = canvas;
        }
        String str = this.mText;
        if (str == null || !this.e) {
            return;
        }
        int length = str.length();
        Paint paint = this.b;
        Rect rect = this.f;
        paint.getTextBounds(str, 0, length, rect);
        float fWidth = (width - rect.width()) / 2.0f;
        float fHeight = ((height - rect.height()) / 2.0f) + rect.height();
        rect.offset((int) fWidth, (int) fHeight);
        int i = rect.left;
        int i2 = this.j;
        rect.set(i - i2, rect.top - i2, rect.right + i2, rect.bottom + i2);
        canvas2.drawRect(rect, this.c);
        canvas2.drawText(this.mText, fWidth, fHeight, paint);
    }

    public MockView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.a = new Paint();
        this.b = new Paint();
        this.c = new Paint();
        this.d = true;
        this.e = true;
        this.mText = null;
        this.f = new Rect();
        this.g = Color.argb(p11.ACTION_MASK, 0, 0, 0);
        this.h = Color.argb(p11.ACTION_MASK, 200, 200, 200);
        this.i = Color.argb(p11.ACTION_MASK, 50, 50, 50);
        this.j = 4;
        a(context, attributeSet);
    }

    public MockView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.a = new Paint();
        this.b = new Paint();
        this.c = new Paint();
        this.d = true;
        this.e = true;
        this.mText = null;
        this.f = new Rect();
        this.g = Color.argb(p11.ACTION_MASK, 0, 0, 0);
        this.h = Color.argb(p11.ACTION_MASK, 200, 200, 200);
        this.i = Color.argb(p11.ACTION_MASK, 50, 50, 50);
        this.j = 4;
        a(context, attributeSet);
    }
}

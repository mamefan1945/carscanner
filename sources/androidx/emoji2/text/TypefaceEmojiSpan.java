package androidx.emoji2.text;

import android.graphics.Canvas;
import android.graphics.Paint;
import android.text.Spanned;
import android.text.TextPaint;
import android.text.style.CharacterStyle;
import android.text.style.MetricAffectingSpan;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TypefaceEmojiSpan extends EmojiSpan {
    public static TextPaint g;
    public TextPaint f;

    public TypefaceEmojiSpan(TypefaceEmojiRasterizer typefaceEmojiRasterizer) {
        super(typefaceEmojiRasterizer);
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0042  */
    /* JADX WARN: Code duplicated, block: B:24:0x0046  */
    @Override // android.text.style.ReplacementSpan
    public void draw(Canvas canvas, CharSequence charSequence, int i, int i2, float f, int i3, int i4, int i5, Paint paint) {
        TextPaint textPaint;
        float f2;
        Paint paint2 = paint;
        TextPaint textPaint2 = null;
        if (charSequence instanceof Spanned) {
            CharacterStyle[] characterStyleArr = (CharacterStyle[]) ((Spanned) charSequence).getSpans(i, i2, CharacterStyle.class);
            if (characterStyleArr.length != 0) {
                if (characterStyleArr.length != 1 || characterStyleArr[0] != this) {
                    TextPaint textPaint3 = this.f;
                    if (textPaint3 == null) {
                        textPaint3 = new TextPaint();
                        this.f = textPaint3;
                    }
                    textPaint2 = textPaint3;
                    textPaint2.set(paint2);
                    for (CharacterStyle characterStyle : characterStyleArr) {
                        if (!(characterStyle instanceof MetricAffectingSpan)) {
                            characterStyle.updateDrawState(textPaint2);
                        }
                    }
                } else if (paint2 instanceof TextPaint) {
                    textPaint2 = (TextPaint) paint2;
                }
            } else if (paint2 instanceof TextPaint) {
                textPaint2 = (TextPaint) paint2;
            }
        } else if (paint2 instanceof TextPaint) {
            textPaint2 = (TextPaint) paint2;
        }
        TextPaint textPaint4 = textPaint2;
        if (textPaint4 == null || textPaint4.bgColor == 0) {
            textPaint = textPaint4;
        } else {
            int color = textPaint4.getColor();
            Paint.Style style = textPaint4.getStyle();
            textPaint4.setColor(textPaint4.bgColor);
            textPaint4.setStyle(Paint.Style.FILL);
            canvas.drawRect(f, i3, f + this.c, i5, textPaint4);
            textPaint = textPaint4;
            textPaint.setStyle(style);
            textPaint.setColor(color);
        }
        if (EmojiCompat.get().isEmojiSpanIndicatorEnabled()) {
            float f3 = i3;
            float f4 = f + this.c;
            float f5 = i5;
            if (g == null) {
                TextPaint textPaint5 = new TextPaint();
                g = textPaint5;
                textPaint5.setColor(EmojiCompat.get().getEmojiSpanIndicatorColor());
                g.setStyle(Paint.Style.FILL);
            }
            f2 = f;
            canvas.drawRect(f2, f3, f4, f5, g);
        } else {
            f2 = f;
        }
        TypefaceEmojiRasterizer typefaceRasterizer = getTypefaceRasterizer();
        float f6 = i4;
        if (textPaint != null) {
            paint2 = textPaint;
        }
        typefaceRasterizer.draw(canvas, f2, f6, paint2);
    }
}

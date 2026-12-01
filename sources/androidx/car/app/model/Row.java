package androidx.car.app.model;

import defpackage.d2;
import defpackage.jj1;
import defpackage.my1;
import defpackage.to;
import defpackage.wj;
import defpackage.yj;
import defpackage.zj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class Row implements Item {
    public static final int IMAGE_TYPE_EXTRA_SMALL = 8;
    public static final int IMAGE_TYPE_ICON = 4;
    public static final int IMAGE_TYPE_LARGE = 2;
    public static final int IMAGE_TYPE_SMALL = 1;
    public static final int NO_DECORATION = -1;
    private static final String YOUR_BOAT = "🚣";
    private final List<Action> mActions;
    private final CarIcon mImage;
    private final boolean mIndexable;
    private final boolean mIsBrowsable;
    private final boolean mIsEnabled;
    private final Metadata mMetadata;
    private final int mNumericDecoration;
    private final OnClickDelegate mOnClickDelegate;
    private final int mRowImageType;
    private final List<CarText> mTexts;
    private final CarText mTitle;
    private final Toggle mToggle;

    public Row(Builder builder) {
        this.mTitle = builder.b;
        this.mTexts = to.a(builder.c);
        this.mImage = builder.d;
        this.mActions = to.a(builder.e);
        this.mNumericDecoration = builder.f;
        this.mToggle = builder.g;
        this.mOnClickDelegate = builder.h;
        this.mMetadata = builder.i;
        this.mIsBrowsable = builder.j;
        this.mRowImageType = builder.k;
        this.mIsEnabled = builder.a;
        this.mIndexable = builder.l;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Row)) {
            return false;
        }
        Row row = (Row) obj;
        if (Objects.equals(this.mTitle, row.mTitle) && Objects.equals(this.mTexts, row.mTexts) && Objects.equals(this.mImage, row.mImage) && Objects.equals(this.mToggle, row.mToggle)) {
            if (Boolean.valueOf(this.mOnClickDelegate == null).equals(Boolean.valueOf(row.mOnClickDelegate == null)) && Objects.equals(this.mMetadata, row.mMetadata) && this.mIsBrowsable == row.mIsBrowsable && this.mRowImageType == row.mRowImageType && this.mIsEnabled == row.isEnabled() && this.mIndexable == row.mIndexable) {
                return true;
            }
        }
        return false;
    }

    public List<Action> getActions() {
        return this.mActions;
    }

    public CarIcon getImage() {
        return this.mImage;
    }

    public Metadata getMetadata() {
        return this.mMetadata;
    }

    public int getNumericDecoration() {
        return this.mNumericDecoration;
    }

    public OnClickDelegate getOnClickDelegate() {
        return this.mOnClickDelegate;
    }

    public int getRowImageType() {
        return this.mRowImageType;
    }

    public List<CarText> getTexts() {
        List<CarText> list = this.mTexts;
        return list != null ? list : Collections.EMPTY_LIST;
    }

    public CarText getTitle() {
        return this.mTitle;
    }

    public Toggle getToggle() {
        return this.mToggle;
    }

    public int hashCode() {
        return Objects.hash(this.mTitle, this.mTexts, this.mImage, this.mToggle, Boolean.valueOf(this.mOnClickDelegate == null), this.mMetadata, Boolean.valueOf(this.mIsBrowsable), Integer.valueOf(this.mRowImageType), Boolean.valueOf(this.mIsEnabled), Boolean.valueOf(this.mIndexable));
    }

    public boolean isBrowsable() {
        return this.mIsBrowsable;
    }

    public boolean isEnabled() {
        return this.mIsEnabled;
    }

    public boolean isIndexable() {
        return this.mIndexable;
    }

    public String toString() {
        StringBuilder sb = new StringBuilder("[title: ");
        sb.append(CarText.toShortString(this.mTitle));
        sb.append(", text count: ");
        List<CarText> list = this.mTexts;
        sb.append(list != null ? list.size() : 0);
        sb.append(", image: ");
        sb.append(this.mImage);
        sb.append(", isBrowsable: ");
        sb.append(this.mIsBrowsable);
        sb.append(", isEnabled: ");
        sb.append(this.mIsEnabled);
        sb.append("]");
        return sb.toString();
    }

    public CharSequence yourBoat() {
        return YOUR_BOAT;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public CarText b;
        public CarIcon d;
        public Toggle g;
        public OnClickDelegate h;
        public boolean j;
        public boolean a = true;
        public final ArrayList c = new ArrayList();
        public final ArrayList e = new ArrayList();
        public int f = -1;
        public Metadata i = Metadata.EMPTY_METADATA;
        public int k = 1;
        public boolean l = true;

        public Builder addAction(Action action) {
            ArrayList arrayList = this.e;
            ArrayList arrayList2 = new ArrayList(arrayList);
            Objects.requireNonNull(action);
            arrayList2.add(action);
            d2.ACTIONS_CONSTRAINTS_ROW.a(arrayList2);
            arrayList.add(action);
            return this;
        }

        public Builder addText(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            zj.TEXT_WITH_COLORS_AND_ICON.b(CarText.create(charSequence));
            this.c.add(CarText.create(charSequence));
            return this;
        }

        public Row build() {
            if (this.b == null) {
                my1.k("A title must be set on the row");
                return null;
            }
            boolean z = this.j;
            ArrayList arrayList = this.e;
            if (z) {
                if (this.g != null) {
                    my1.k("A browsable row must not have a toggle set");
                    return null;
                }
                if (this.h == null) {
                    my1.k("A browsable row must have its onClickListener set");
                    return null;
                }
                if (!arrayList.isEmpty()) {
                    my1.k("A browsable row must not have a secondary action set");
                    return null;
                }
            }
            if (this.g != null) {
                if (this.h != null) {
                    my1.k("If a row contains a toggle, it must not have an onClickListener set");
                    return null;
                }
                if (this.f != -1) {
                    my1.k("If a row contains a toggle, it must not have a numeric decoration set");
                    return null;
                }
                if (!arrayList.isEmpty()) {
                    my1.k("If a row contains a toggle, it must not have a secondary action set");
                    return null;
                }
            }
            return new Row(this);
        }

        public Builder setBrowsable(boolean z) {
            this.j = z;
            return this;
        }

        public Builder setEnabled(boolean z) {
            this.a = z;
            return this;
        }

        public Builder setImage(CarIcon carIcon, int i) {
            wj wjVar = wj.UNCONSTRAINED;
            Objects.requireNonNull(carIcon);
            wjVar.b(carIcon);
            this.d = carIcon;
            this.k = i;
            return this;
        }

        public Builder setIndexable(boolean z) {
            this.l = z;
            return this;
        }

        public Builder setMetadata(Metadata metadata) {
            this.i = metadata;
            return this;
        }

        public Builder setNumericDecoration(int i) {
            if (i >= 0 || i == -1) {
                this.f = i;
                return this;
            }
            jj1.k("Decoration should be positive, zero, or equal to NO_DECORATION. Instead, was %d", new Object[]{Integer.valueOf(i)});
            return null;
        }

        public Builder setOnClickDelegate(OnClickDelegate onClickDelegate) {
            this.h = onClickDelegate;
            return this;
        }

        public Builder setOnClickListener(OnClickListener onClickListener) {
            this.h = OnClickDelegateImpl.create(onClickListener);
            return this;
        }

        public Builder setTitle(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            CarText carTextCreate = CarText.create(charSequence);
            if (carTextCreate.isEmpty()) {
                jj1.h("The title cannot be null or empty");
                return null;
            }
            zj.TEXT_AND_ICON.b(carTextCreate);
            this.b = carTextCreate;
            return this;
        }

        public Builder setToggle(Toggle toggle) {
            Objects.requireNonNull(toggle);
            this.g = toggle;
            return this;
        }

        public Builder setImage(CarIcon carIcon) {
            Objects.requireNonNull(carIcon);
            return setImage(carIcon, 1);
        }

        public Builder addText(CarText carText) {
            zj zjVar = zj.TEXT_WITH_COLORS_AND_ICON;
            Objects.requireNonNull(carText);
            zjVar.b(carText);
            this.c.add(carText);
            return this;
        }

        public Builder setTitle(CarText carText) {
            Objects.requireNonNull(carText);
            if (!carText.isEmpty()) {
                zj.TEXT_AND_ICON.b(carText);
                this.b = carText;
                return this;
            }
            jj1.h("The title cannot be null or empty");
            return null;
        }
    }

    public Row row() {
        return this;
    }

    private Row() {
        this.mTitle = null;
        List list = Collections.EMPTY_LIST;
        this.mTexts = list;
        this.mImage = null;
        this.mActions = list;
        this.mNumericDecoration = -1;
        this.mToggle = null;
        this.mOnClickDelegate = null;
        this.mMetadata = Metadata.EMPTY_METADATA;
        this.mIsBrowsable = false;
        this.mRowImageType = 1;
        this.mIsEnabled = true;
        this.mIndexable = true;
    }
}

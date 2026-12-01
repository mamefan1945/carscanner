package androidx.car.app.model;

import defpackage.b2;
import defpackage.yj;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class GridSection extends Section<GridItem> {
    public static final int ITEM_IMAGE_SHAPE_CIRCLE = 2;
    public static final int ITEM_IMAGE_SHAPE_UNSET = 1;
    public static final int ITEM_SIZE_LARGE = 3;
    public static final int ITEM_SIZE_MEDIUM = 2;
    public static final int ITEM_SIZE_SMALL = 1;
    private final int mItemImageShape;
    private final int mItemSize;

    private GridSection(Builder builder) {
        super(builder);
        this.mItemSize = builder.d;
        this.mItemImageShape = builder.e;
    }

    @Override // androidx.car.app.model.Section
    public boolean equals(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof GridSection)) {
            return false;
        }
        GridSection gridSection = (GridSection) obj;
        return super.equals(gridSection) && this.mItemImageShape == gridSection.mItemImageShape && this.mItemSize == gridSection.mItemSize;
    }

    public int getItemImageShape() {
        return this.mItemImageShape;
    }

    public int getItemSize() {
        return this.mItemSize;
    }

    @Override // androidx.car.app.model.Section
    public int hashCode() {
        return Objects.hash(Integer.valueOf(super.hashCode()), Integer.valueOf(this.mItemImageShape), Integer.valueOf(this.mItemSize));
    }

    @Override // androidx.car.app.model.Section
    public String toString() {
        StringBuilder sb = new StringBuilder("GridSection { itemSize: ");
        sb.append(this.mItemSize);
        sb.append(", itemImageShape: ");
        sb.append(this.mItemImageShape);
        sb.append(", ");
        return b2.s(sb, super.toString(), " }");
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends Section.BaseBuilder<GridItem, Builder> {
        public int d = 1;
        public int e = 1;

        public GridSection build() {
            return new GridSection(this);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.GridSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder clearItems() {
            return super.clearItems();
        }

        public Builder setItemImageShape(int i) {
            this.e = i;
            return this;
        }

        public Builder setItemSize(int i) {
            this.d = i;
            return this;
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.GridSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setItems(List list) {
            return super.setItems(list);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.GridSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setNoItemsMessage(CarText carText) {
            return super.setNoItemsMessage(carText);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.GridSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setTitle(CarText carText) {
            return super.setTitle(carText);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.GridSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setNoItemsMessage(CharSequence charSequence) {
            return super.setNoItemsMessage(charSequence);
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [androidx.car.app.model.GridSection$Builder, java.lang.Object] */
        @Override // androidx.car.app.model.Section.BaseBuilder
        public /* bridge */ /* synthetic */ Builder setTitle(CharSequence charSequence) {
            return super.setTitle(charSequence);
        }
    }

    private GridSection() {
        this.mItemSize = 1;
        this.mItemImageShape = 1;
    }
}
